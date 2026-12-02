import pyopencl as cl
import numpy as np

def init_opencl():
    try:
        platform = cl.get_platforms()[0]

        device = platform.get_devices()[0]

        ctx = cl.Context([device])

        commQ = cl.CommandQueue(ctx, device)

        with open("C:/Users/gui/Documents/TAPDI/pratica5/prog.cl", "r") as file:
            global prog
            prog = cl.Program(ctx, file.read())
            prog.build()
        return ctx, commQ, prog
    except Exception as e:
        print("Erro:", e)
        return None, None, None


def execute_kernel(ctx, commQ, kernel , IN, constant, OUT):
    copy_IN = np.array(IN)
    globalWorkSize = (70,1)
    workGroupSize = (10,1)

    kernelName = kernel

    bufferIn = cl.Buffer(ctx,
                          flags= cl.mem_flags.COPY_HOST_PTR | cl.mem_flags.READ_WRITE, hostbuf=copy_IN)
    bufferOut = cl.Buffer(ctx,
                          flags= cl.mem_flags.COPY_HOST_PTR | cl.mem_flags.READ_WRITE, hostbuf=OUT)   
    
    kernelName.set_arg( 0, bufferIn)
    kernelName.set_arg( 1, np.int32(constant))
    kernelName.set_arg( 2, bufferOut)

    kernelEvent = cl.enqueue_nd_range_kernel( commQ, kernelName,
                                             global_work_size= globalWorkSize, local_work_size= workGroupSize )
    
    kernelEvent.wait()

    cl.enqueue_copy(commQ, OUT, bufferOut)
    cl.enqueue_copy(commQ, copy_IN, bufferIn)

    commQ.finish()

    print(f"string de entrada - {copy_IN}")
    print(f"string de saida - {OUT}")

    bufferIn.release()
    bufferOut.release()


# Exemplo de uso:
if __name__ == "__main__":
    ctx, commQ, prog = init_opencl()
    if ctx:
        print("OpenCL inicializado com sucesso!")
        try:
            arrayIn = np.arange(1,26, dtype=np.int32)
            constant = 8
            arrayOut = np.zeros(1, dtype=np.int32)
            
            execute_kernel(ctx, commQ, prog.power2, arrayIn, constant, arrayOut)

        except Exception as e:
            print("Erro ao configurar o kernel:", e)
    else:
        print("Falha na inicialização do OpenCL.")
