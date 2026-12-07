`timescale 1ns / 1ps

module Mux_1b_2(
        input  in0,
        input  in1,
        input  sel,
        output out
    );
    
    assign out = (sel == 1'b1) ? in1 : in0;
    
endmodule
