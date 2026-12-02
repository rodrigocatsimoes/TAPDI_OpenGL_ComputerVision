@echo off
rem glslangValidator -h > help.txt

glslangValidator 08-vs.vert -V -o 08-vs.spv
glslangValidator 08-ps.frag -V -o 08-ps.spv

pause