import cv2
import os

threshold = 0.1  # Ajusta conforme necessário

base_dir = os.path.dirname(os.path.abspath(__file__))

protoFile = os.path.join(base_dir,"pose", "mpi", "pose_deploy_linevec_faster_4_stages.prototxt")
weightsFile = os.path.join(base_dir, "pose", "mpi", "pose_iter_160000.caffemodel")
net = cv2.dnn.readNetFromCaffe(protoFile, weightsFile)

# Usa tamanho fixo para o modelo MPI
inWidth = 368
inHeight = 368

cap = cv2.VideoCapture(0)  # Usa webcam

while True:
    ret, frame = cap.read()
    if not ret:
        break

    frameWidth = frame.shape[1]
    frameHeight = frame.shape[0]

    inpBlob = cv2.dnn.blobFromImage(frame, 1.0 / 255, (inWidth, inHeight), (0, 0, 0), swapRB=False, crop=False)
    net.setInput(inpBlob)
    output = net.forward()

    H = output.shape[2]
    W = output.shape[3]

    points = []
    for i in range(15):
        probMap = output[0, i, :, :]
        minVal, prob, minLoc, point = cv2.minMaxLoc(probMap)
        x = int((frameWidth * point[0]) / W)
        y = int((frameHeight * point[1]) / H)

        if prob > threshold:
            cv2.circle(frame, (x, y), 8, (0, 255, 255), thickness=-1, lineType=cv2.FILLED)
            cv2.putText(frame, "{}".format(i), (x, y), cv2.FONT_HERSHEY_SIMPLEX, 1.0, (0, 0, 255), 2, lineType=cv2.LINE_AA)
            points.append((x, y))
        else:
            points.append(None)

    cv2.imshow("Output-Keypoints", frame)
    if cv2.waitKey(1) & 0xFF == 27:  # Pressiona ESC para sair
        break

cap.release()
cv2.destroyAllWindows()