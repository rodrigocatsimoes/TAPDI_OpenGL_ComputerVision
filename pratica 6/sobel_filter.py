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

def execute_kernel(ctx, commQ, kernel , IN_bgra, OUT_bgra, height, width, threshold1, threshold2):
    globalWorkSize = (width, height)
    kernelName = kernel

    # 1. Definir formato BGRA (4 canais)
    imgFormat = cl.ImageFormat(cl.channel_order.BGRA, cl.channel_type.UNSIGNED_INT8)

    # 2. CORREÇÃO (Depreciação): Use cl.create_image
    bufferFilter = cl.create_image(
            ctx,
            flags=cl.mem_flags.COPY_HOST_PTR | cl.mem_flags.READ_ONLY,
            format= imgFormat,
            shape=(width, height),
            pitches=(IN_bgra.strides[0], IN_bgra.strides[1]),
            hostbuf=IN_bgra.data)
    
    # 3. CORREÇÃO (Depreciação): Use cl.create_image
    bufferOut = cl.create_image(
            ctx,
            flags=cl.mem_flags.COPY_HOST_PTR | cl.mem_flags.WRITE_ONLY,
            format= imgFormat,
            shape=(width, height),
            pitches=(OUT_bgra.strides[0], OUT_bgra.strides[1]),
            hostbuf=OUT_bgra.data)

    # 4. Ordem correta dos argumentos (Assumindo C: imageIn, imageOut, w, h, t1, t2)
    kernelName.set_arg( 0, bufferFilter)
    kernelName.set_arg( 1, bufferOut)
    kernelName.set_arg( 2, np.int32( width ))
    kernelName.set_arg( 3, np.int32( height ))
    kernelName.set_arg( 4, np.int32( threshold1 ))
    kernelName.set_arg( 5, np.int32( threshold2 ))

    # 5. Executar
    kernelEvent = cl.enqueue_nd_range_kernel( commQ, kernelName, globalWorkSize, None)
    kernelEvent.wait()

    
    cl.enqueue_copy(
        commQ,
        OUT_bgra,       
        bufferOut,      
        origin=(0, 0),
        region=(width, height)
    ).wait() 

    print("- execute GPU--- %s seconds ---" % (time.time() - start_time))

    # 7. Converter de BGRA (4ch) para BGR (3ch) para visualização
    OUT_display = cv.cvtColor(OUT_bgra, cv.COLOR_BGRA2BGR)
    

    try:
            # 1. Definir o nome da janela
        window_name = "Imagem Grande"
        
        # 2. Criar a janela com a flag WINDOW_NORMAL (permite redimensionar)
        cv.namedWindow(window_name, cv.WINDOW_NORMAL)
        
        # 3. Mostrar a imagem nessa janela
        cv.imshow(window_name, OUT_bgra)
        
        cv.waitKey(0)
        cv.destroyAllWindows()
    finally:
        bufferFilter.release()
        bufferOut.release()



# Exemplo de uso:
if __name__ == "__main__":

    start_time = time.time()

    ctx, commQ, prog = init_opencl()
    if ctx:
        print("OpenCL inicializado com sucesso!")
        try:
            img = cv.imread("C:/Users\gui\Documents\TAPDI\pratica6\IMG_20230805_173638.jpg").astype(np.uint8)
            height, width, channels = img.shape
            img = cv.cvtColor(img, cv.COLOR_BGR2BGRA)
            imgout = img.copy()


            if img is None:
                print("Image not found or unable to open.")


            threshold1 = 100
            threshold2 = 80

            execute_kernel(ctx, commQ, prog.sobel, img, imgout, height, width, threshold1, threshold2)


        except Exception as e:
            print("Erro ao configurar o kernel:", e) 
    else:
        print("Falha na inicialização do OpenCL.")
