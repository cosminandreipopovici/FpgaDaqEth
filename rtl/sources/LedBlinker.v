`timescale 1ns / 1ps

module LedBlinker(
    input        clk,
    input        reset,
    output       led
    );
    
    reg blinker;
    reg [27:0] timer_1s;
    wire one_second_passed;
    
    always @(posedge clk) begin
        if(reset==1'b1) begin
            timer_1s <= 64'd0;
            blinker  <=  1'd0;
        end
        else if(one_second_passed==1'b1) begin
            timer_1s <= 64'd0;
            blinker  <= ~blinker;
        end    
        else 
            timer_1s<=timer_1s+1;
    end        
    assign one_second_passed=(timer_1s==28'd100000000);
    
    assign led = blinker;
         
endmodule
