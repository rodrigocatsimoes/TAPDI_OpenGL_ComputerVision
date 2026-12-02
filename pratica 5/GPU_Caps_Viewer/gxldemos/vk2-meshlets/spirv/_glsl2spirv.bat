@echo off
rem glslangValidator -h > help.txt

rem glslangValidator.exe can be found in {GeeXLab win64}/spirv/ folder.

glslangValidator ms.mesh -V -o ms.spv
glslangValidator ps.frag -V -o ps.spv
glslangValidator vs.vert -V -o vs.spv

pause