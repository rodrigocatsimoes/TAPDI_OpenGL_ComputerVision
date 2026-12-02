__constant sampler_t sampler = 
            CLK_NORMALIZED_COORDS_FALSE | //Natural coordinates
            CLK_ADDRESS_CLAMP_TO_EDGE | //Clamp to zeros
            CLK_FILTER_NEAREST;




__kernel void brigh_cont(__global uchar* image, int h, int w, int padding, int bright, float cont ,__global uchar* imageOut){
    int x = get_global_id(0);
    int y = get_global_id(1);
    
    if ((x < w) && (y < h)) { // check if x and y are valid image coordinates
        
        int idx = y * (w*3 + padding) + x*3 ;

        for (int c = 0; c < 3; c++) {
        float pixel = (float)image[idx + c];
        pixel = pixel * cont + bright;

        if (pixel < 0) pixel = 0;
        if (pixel > 255) pixel = 255;
        imageOut[idx + c] = (uchar)pixel;
        }
    }
}

__kernel void sobel(__read_only image2d_t image,  __write_only image2d_t imageOut, int w, int h, int threshold1, int threshold2){

    int iX = get_global_id(0);
    int iY = get_global_id(1);

    uint4 mask[3][3];
    int maskX[3][3] = {{-1,0,1},{-2,0,2},{-1,0,1}};
    int maskY[3][3] = {{-1,-2,-1},{0,0,0},{1,2,1}};
    float Rx = 0,Ry = 0;
    float Gx = 0,Gy = 0;
    float Bx = 0,By = 0;
    uint4 white = (uint4)(255, 255, 255 , 255);
    uint4 black = (uint4)(0, 0, 0 , 255);


    if ((iX >= 0)&&(iX < w) && (iY >= 0)&&(iY < h)) {
        for(int x=0; x < 3 ; x++){
            for(int y=0; y < 3; y++){
                mask[x][y] = read_imageui( image, sampler, (int2)(iX + x-1, iY + y-1));
                Rx += maskX[x][y] * (float)mask[x][y].x;
                Gx += maskX[x][y] * (float)mask[x][y].y;
                Bx += maskX[x][y] * (float)mask[x][y].z;
                
                Ry += maskY[x][y] * (float)mask[x][y].x;
                Gy += maskY[x][y] * (float)mask[x][y].y;
                By += maskY[x][y] * (float)mask[x][y].z;
            }
        }

        float Gr = hypot(Rx,Ry);//Gr = sqrt(Rx * Rx + Ry * Ry);
        float Gg = hypot(Gx,Gy);//Gr = sqrt(Rx * Rx + Ry * Ry);
        float Gb = hypot(Bx,By);//Gr = sqrt(Rx * Rx + Ry * Ry);

        float diff = fabs(Gr - Gg) + fabs(Gr - Gb) + fabs(Gg - Gb);
        float avg = (Gr +Gg + Gb ) / 3;

        if(diff < threshold1 && avg > threshold2){
            write_imageui( imageOut, (int2)(iX,iY) , white );
        }else{
            write_imageui( imageOut, (int2)(iX,iY) , black );
        }
    }
}