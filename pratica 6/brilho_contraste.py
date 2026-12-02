import pyopencl as cl
import numpy as np
import cv2 as cv
import time

def init_opencl():
    try:
        platform = cl.get_platforms()[0]

        device = platform.get_devices()[0]

        ctx = cl.Context([device])

        commQ = cl.CommandQueue(ctx, device)

        with open("C:/Users/gui/Documents/TAPDI/pratica6/prog.cl", "r") as file:
            global prog
            prog = cl.Program(ctx, file.read())
            prog.build()
        return ctx, commQ, prog
    except Exception as e:
        print("Erro:", e)
        return None, None, None


def execute_kernel(ctx, commQ, kernel , IN, OUT, height, width, padding, bright, contrast):
    copy_IN = np.array(IN)
    globalWorkSize = (width, height)

    kernelName = kernel

    bufferIn = cl.Buffer(ctx,
                          flags= cl.mem_flags.COPY_HOST_PTR | cl.mem_flags.READ_WRITE, hostbuf=copy_IN)
    bufferOut = cl.Buffer(ctx,
                          flags= cl.mem_flags.COPY_HOST_PTR | cl.mem_flags.READ_WRITE, hostbuf=OUT)

    kernelName.set_arg( 0, bufferIn)
    kernelName.set_arg( 1, np.int32( height ))
    kernelName.set_arg( 2, np.int32( width ))
    kernelName.set_arg( 3, np.int32( padding ))
    kernelName.set_arg( 4, np.int32( bright ))
    kernelName.set_arg( 5, np.float32( contrast ))
    kernelName.set_arg( 6, bufferOut)

    kernelEvent = cl.enqueue_nd_range_kernel( commQ, kernelName,globalWorkSize,None)

    kernelEvent.wait()

    cl.enqueue_copy(commQ, OUT, bufferOut)
    cl.enqueue_copy(commQ, copy_IN, bufferIn)

    commQ.finish()

    print("- execute GPU--- %s seconds ---" % (time.time() - start_time))

    # print(f"string de entrada - {copy_IN}")
    # print(f"string de saida - {OUT}")
    OUT_reshaped = OUT.reshape((height, width, 3)).astype(np.uint8)
    cv.imshow("Output Image", OUT_reshaped)
    cv.waitKey(0)
    cv.destroyAllWindows()

    bufferIn.release()
    bufferOut.release()



# Exemplo de uso:
if __name__ == "__main__":

    start_time = time.time()

    ctx, commQ, prog = init_opencl()
    if ctx:
        print("OpenCL inicializado com sucesso!")
        try:
            img = cv.imread("C:/Users\gui\Documents\TAPDI\pratica6\Picture1.png").astype(np.uint8)

            img_array = np.asarray(img)
            imgout = np.zeros_like(img_array)

            if img is None:
                print("Image not found or unable to open.")

            height, width, channels = img.shape
            pad = img.strides[0] - width * img.strides[1] * img.itemsize

            bright = 0
            cont = 1

            # cv.imshow("img", img)
            # cv.waitKey(0)
            # cv.destroyAllWindows()

            execute_kernel(ctx, commQ, prog.brigh_cont, img_array, imgout, height, width, pad, bright, cont)

            start_time2 = time.time()
            img = adjusted = cv.convertScaleAbs(img, alpha=cont, beta=bright)
            print("- execute CPU--- %s seconds ---" % (time.time() - start_time2))

            cv.imshow("Output Image", img)
            cv.waitKey(0)
            cv.destroyAllWindows()


        except Exception as e:
            print("Erro ao configurar o kernel:", e)
    else:
        print("Falha na inicialização do OpenCL.")
