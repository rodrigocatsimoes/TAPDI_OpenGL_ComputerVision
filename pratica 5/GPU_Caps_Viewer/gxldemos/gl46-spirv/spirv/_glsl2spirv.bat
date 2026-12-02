@echo off
rem glslangValidator -h > help.txt

glslangValidator vs.vert -G -o vs.spv
glslangValidator ps.frag -G -o ps.spv

pause