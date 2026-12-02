__kernel void power2(__global int* arr, int valor, __global int* sum_out)
{
int i = get_global_id(0);
atomic_add(&sum_out[0], valor * arr[i]);
}