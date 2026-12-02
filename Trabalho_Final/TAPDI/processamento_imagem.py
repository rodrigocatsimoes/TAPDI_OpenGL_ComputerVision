import pyopencl as cl
import numpy as np
import cv2 as cv
import time
import warnings
from flask import Flask, request, jsonify
import os

warnings.filterwarnings("ignore", category=DeprecationWarning)

app = Flask(__name__)
cfg = {
    "pose_threshold": 0.1,
    "pose_inWidth": 368,
    "pose_inHeight": 368,
    "show_forward_time": False,

    "tm_top_margin": 40,
    "tm_scale": 0.5,

    "viola_interval": 0.5,

    "vj_scaleFactor": 1.3,
    "vj_minNeighbors": 5,

}

@app.post("/vars")
def set_vars():
    data = request.get_json(silent=True) or {}

    # atualiza apenas as chaves conhecidas
    for k, v in data.items():
        if k in cfg:
            cfg[k] = v

    # pequenas conversoes seguras
    cfg["pose_threshold"] = float(cfg["pose_threshold"])
    cfg["pose_inWidth"] = int(cfg["pose_inWidth"])
    cfg["pose_inHeight"] = int(cfg["pose_inHeight"])
    cfg["tm_top_margin"] = int(cfg["tm_top_margin"])
    cfg["tm_scale"] = float(cfg["tm_scale"])
    cfg["viola_interval"] = float(cfg["viola_interval"])
    cfg["vj_scaleFactor"] = float(cfg["vj_scaleFactor"])
    cfg["vj_minNeighbors"] = int(cfg["vj_minNeighbors"])
    cfg["show_forward_time"] = bool(cfg["show_forward_time"])

    return jsonify({"ok": True, "cfg": cfg})




POSE_PAIRS = [
    [1,2], [1,5], [2,3], [3,4], [5,6], [6,7],
    [1,8], [8,9], [9,10], [1,11], [11,12], [12,13],
    [1,0], [0,14], [14,16], [0,15], [15,17]
]

threshold = 0.1
top_margin = 40
size_template = 0.5
intervalo_viola = 0.5
scaleFactor_viola = 1.3
minNeighbors_viola = 5

BASE_DIR = os.path.dirname(os.path.abspath(__file__))
protoFile = os.path.join(BASE_DIR, "pose", "coco", "pose_deploy_linevec.prototxt")
weightsFile = os.path.join(BASE_DIR, "pose", "coco", "pose_iter_440000.caffemodel")
opencl_path = os.path.join(BASE_DIR, "prog_final.cl")
models_path = os.path.join(BASE_DIR, "models")
haar_path = os.path.join(models_path, "haarcascade_frontalface_alt2.xml")

# resolução para o openpose
inWidth = 368
inHeight = 368

# Para veres se o forward está rápido (GPU) ou lento (CPU)
show_forward_time = False


def init_opencl():
    platform = cl.get_platforms()[0]
    device = platform.get_devices()[0]
    ctx = cl.Context([device])
    commQ = cl.CommandQueue(ctx, device)


    with open(opencl_path, "r") as f:
        src = f.read()

    prog = cl.Program(ctx, src).build()
    return ctx, commQ, prog, device,

def Viola_Jones(frame):
    gray = cv.cvtColor(frame, cv.COLOR_BGR2GRAY)

    haar = cv.CascadeClassifier(haar_path)
    if haar.empty():
        print("XML file not found")
        exit(0)

    faces = haar.detectMultiScale(gray, scaleFactor = scaleFactor_viola, minNeighbors = minNeighbors_viola)

    print(faces)
    for (x, y, w, h) in faces:
        template = frame[y:y+h, x:x+w]

    if len(faces) == 0:
        print("No faces detected")
        template = frame

    cv.imshow("Viola", template)

    return template

def run_GPU(ctx, q, prog, img, template, top_margin, inicio, size):

    gray_img = cv.cvtColor(img, cv.COLOR_BGR2GRAY)
    gray_templ = cv.cvtColor(template, cv.COLOR_BGR2GRAY)

    H, W = gray_img.shape
    th, tw = gray_templ.shape

    #se o template for muito grande
    if tw > 0.9*W or th > 0.9*H:
        print("SKIP: template grande", tw, th, "vs", W, H)
        return img

    gray_img = cv.resize(gray_img, None, fx=size, fy=size)
    gray_templ = cv.resize(gray_templ, None, fx=size, fy=size)

    H_re, W_re = gray_img.shape
    th_re, tw_re = gray_templ.shape


    w_kernel_temp = W_re - tw_re + 1
    h_kernel_temp = H_re - th_re + 1
    if w_kernel_temp <= 0 or h_kernel_temp <= 0:
        raise ValueError("Template maior que a imagem.")

    fmt_in = cl.ImageFormat(cl.channel_order.R, cl.channel_type.UNORM_INT8)
    fmt_bgra = cl.ImageFormat(cl.channel_order.BGRA, cl.channel_type.UNSIGNED_INT8)

    img_cl = cl.Image(
        ctx, cl.mem_flags.READ_ONLY | cl.mem_flags.COPY_HOST_PTR,
        fmt_in, shape=(W_re, H_re), hostbuf=gray_img
    )
    templ_cl = cl.Image(
        ctx, cl.mem_flags.READ_ONLY | cl.mem_flags.COPY_HOST_PTR,
        fmt_in, shape=(tw_re, th_re), hostbuf=gray_templ
    )

       # Global outputs: max score and location
    max_score_host = np.array([-2147483648], dtype=np.int32)  # init to very low
    max_loc_host = np.zeros((1, 2), dtype=np.int32)

    max_score_cl = cl.Buffer(ctx, cl.mem_flags.READ_WRITE | cl.mem_flags.COPY_HOST_PTR, hostbuf=max_score_host)
    max_loc_cl = cl.Buffer(ctx, cl.mem_flags.READ_WRITE | cl.mem_flags.COPY_HOST_PTR, hostbuf=max_loc_host)

    # Launch kernel
    kernel_Correlation_Max.set_args(
        img_cl, templ_cl,
        np.int32(W_re), np.int32(H_re),
        np.int32(tw_re), np.int32(th_re),
        max_score_cl, max_loc_cl,
    )

    t0 = time.time()
    cl.enqueue_nd_range_kernel(q, kernel_Correlation_Max, (w_kernel_temp, h_kernel_temp), None).wait()
    q.finish()
    print("Kernel Correlation_Max GPU:", time.time() - t0, "s")

    if(inicio == 0):
        return None

    img_bgra = cv.cvtColor(img, cv.COLOR_BGR2BGRA)
    img_color_cl = cl.Image(
        ctx, cl.mem_flags.READ_ONLY | cl.mem_flags.COPY_HOST_PTR,
        fmt_bgra, shape=(W, H), hostbuf=img_bgra
    )
    out_img = np.empty_like(img_bgra)
    out_img_cl = cl.Image(
        ctx, cl.mem_flags.WRITE_ONLY,
        fmt_bgra, shape=(W, H)
    )

    kernel_translation.set_args(
        img_color_cl, out_img_cl,
        np.int32(W), np.int32(H),
        np.int32(tw), np.int32(th),
        np.int32(top_margin),max_loc_cl, np.int32(1/size)  
        )

    t0 = time.time()
    cl.enqueue_nd_range_kernel(q, kernel_translation, (W, H), None).wait()
    q.finish()
    print("Kernel Traslation GPU:", time.time() - t0, "s")

    cl.enqueue_copy(q, out_img, out_img_cl, origin=(0,0,0), region=(W,H,1)).wait()

    # Convert BGRA to BGR for display convenience
    out_bgr = cv.cvtColor(out_img, cv.COLOR_BGRA2BGR)

    return out_bgr

if __name__ == "__main__":

    net = cv.dnn.readNetFromCaffe(protoFile, weightsFile)

    # ======= CUDA (DNN) ON (com fallback para CPU) =======
    use_cuda = False
    cuda_count = 0
    try:
        cuda_count = cv.cuda.getCudaEnabledDeviceCount()
    except Exception:
        cuda_count = 0

    if cuda_count > 0:
        try:
            net.setPreferableBackend(cv.dnn.DNN_BACKEND_CUDA)
            # Podes trocar para FP16 se quiseres testar:
            net.setPreferableTarget(cv.dnn.DNN_TARGET_CUDA_FP16)
            #net.setPreferableTarget(cv.dnn.DNN_TARGET_CUDA)
            use_cuda = True
        except Exception as e:
            print("[WARN] Não consegui ativar CUDA no DNN, vou usar CPU. Erro:", e)

    print(f"[INFO] CUDA devices: {cuda_count} | DNN backend: {'CUDA' if use_cuda else 'CPU'}")
    # ================================================

    #opencl init
    ctx, q, prog, device = init_opencl()
    kernel_Correlation_Max = prog.Correlation_Max
    kernel_translation = prog.Translation
    kernel_setold = prog.SetOldCoords


    print("OpenCL OK:", device.name)

    img = cv.VideoCapture(0)
    ret, frame = img.read()
    height, width = frame.shape[:2]

    inicio = 0
    viola_timer = time.time()
    template_timer = time.time()
    template = frame
    while(True):
        ret, frame = img.read()
        if not ret:
            break
        if(viola_timer + intervalo_viola < time.time()):
            template = Viola_Jones(frame)
            viola_timer = time.time()

        if(template_timer + 0.01 < time.time()):
            out_map = run_GPU(ctx, q, prog, frame, template, top_margin, inicio=inicio, size = size_template)
            template_timer = time.time()

        if inicio !=0:
            frameWidth = out_map.shape[1]
            frameHeight = out_map.shape[0]

            inpBlob = cv.dnn.blobFromImage(
                out_map, 1.0 / 255, (inWidth, inHeight),
                (0, 0, 0), swapRB=False, crop=False
            )

            net.setInput(inpBlob)

            t0 = time.time()
            output = net.forward()
            dt = time.time() - t0

            if show_forward_time:
                cv.putText(out_map, f"forward: {dt*1000:.1f} ms ({'CUDA' if use_cuda else 'CPU'})",
                            (10, 30), cv.FONT_HERSHEY_SIMPLEX, 0.7, (0, 255, 0), 2, lineType=cv.LINE_AA)

            H_out = output.shape[2]
            W_out = output.shape[3]

            points = []
            for i in range(18):
                probMap = output[0, i, :, :]
                minVal, prob, minLoc, point = cv.minMaxLoc(probMap)

                x = int((frameWidth * point[0]) / W_out)
                y = int((frameHeight * point[1]) / H_out)

                if prob > threshold:
                    cv.circle(out_map, (x, y), 8, (0, 255, 255), thickness=-1, lineType=cv.FILLED)
                    cv.putText(out_map, "{}".format(i), (x, y),
                                cv.FONT_HERSHEY_SIMPLEX, 1.0, (0, 0, 255), 2, lineType=cv.LINE_AA)
                    points.append((x, y))
                else:
                    points.append(None)

            for pair in POSE_PAIRS:
                partA = pair[0]
                partB = pair[1]
                if points[partA] and points[partB]:
                    cv.line(out_map, points[partA], points[partB], (0, 255, 0), 3)

            cv.imshow("Output-Keypoints", out_map)
            if cv.waitKey(1) & 0xFF == 27:  # ESC
                break

        inicio = 1


    img.release()
    cv.destroyAllWindows()