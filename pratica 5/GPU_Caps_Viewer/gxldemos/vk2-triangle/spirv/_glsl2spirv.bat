@echo off
rem glslangValidator -h > help.txt

glslangValidator 02-vs.vert -V -o 02-vs.spv
glslangValidator 02-ps.frag -V -o 02-ps.spv

pause