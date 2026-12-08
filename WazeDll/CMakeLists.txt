cmake_minimum_required(VERSION 3.20)
project(WazeDll CXX)

set(CMAKE_CXX_STANDARD 17)
set(CMAKE_CXX_STANDARD_REQUIRED ON)

add_library(waze SHARED dllmain.cpp)

target_link_libraries(waze PRIVATE
    dwmapi
    d3d9
)

set_target_properties(waze PROPERTIES
    OUTPUT_NAME "waze"
    PREFIX      ""
)
