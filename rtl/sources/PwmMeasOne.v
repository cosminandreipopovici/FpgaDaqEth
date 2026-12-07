`timescale 1ns / 1ps

module PwmMeasOne(
    input clk_100,
    input reset,

    input channel,
    input pwmMeasTrigger,

    output reg [15:0] high,
    output reg [15:0] low
);

    reg        prevState;
    reg        actState;
    reg [15:0] cnt;

    localparam PWM_CNT_LIM = 16'hFFFF;

    always @(posedge clk_100) begin
        if(reset == 1'b1) begin
            prevState <=  1'd0;
            actState  <=  1'd0;
            cnt       <= 16'd0;
            high      <= 16'd0;
            low       <= 16'd0;
        end
        else if(pwmMeasTrigger == 1'b1 )begin
            prevState <= actState;
            actState  <= channel;

            if(prevState == actState) begin
                if(cnt < PWM_CNT_LIM) begin
                    cnt <= cnt + 16'd1;
                end
                else begin
                    if(actState == 1'b1) begin
                        high <= cnt;
                        low  <= 16'd0;
                    end
                    else begin
                        low  <= cnt;
                        high <= 16'd0;
                    end
                end
            end
            else begin
                if(actState == 1'b1) begin
                    low  <= cnt; 
                end
                else begin
                    high <= cnt;
                end
                cnt <= 16'd1;
            end
        end
    end

endmodule
