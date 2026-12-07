`timescale 1ns / 1ps

module PwmSampleRateGenerator(
    input clk_100,
    input reset,

    input [7:0] samplePeriod, // value - 1 

    output pwmMeasTrigger
);

    reg [7:0] cnt;

    always @(posedge clk_100) begin
        if(reset == 1'b1) begin
            cnt <= 8'd0;
        end
        else if(cnt < samplePeriod) begin
            cnt <= cnt + 8'd1;
        end
        else if(cnt == samplePeriod) begin
            cnt <= 8'd0;
        end
    end

    assign pwmMeasTrigger = (cnt == samplePeriod);

endmodule