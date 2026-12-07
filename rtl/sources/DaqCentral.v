`timescale 1ns / 1ps

module DaqCentral(
    input            clk,
    input            reset,
    
    input            CMD_Commit,
    input      [7:0] CMD_Type,
    input      [7:0] CMD_Data,
    
    output reg       DQ_REPLY_Commit,
    output reg       DQ_Suspend,
    
    input            REP_Busy
);
    
    reg clr;
    
    
    always @(posedge clk) begin
        if(reset==1'b1) begin
            DQ_REPLY_Commit <= 1'd0;
            clr             <= 1'd0;
        end
        else if(clr==1'b1) begin
            DQ_REPLY_Commit <= 1'd0;
            clr             <= 1'd0;
        end
        else if(CMD_Commit==1'b1 && CMD_Type==8'hD0 && REP_Busy==1'b0) begin
            DQ_REPLY_Commit <= 1'b1;
            clr             <= 1'b1;
        end
    end
    
    always @(posedge clk) begin
        if(reset == 1'b1) begin
            DQ_Suspend      <= 1'b0;
        end
        else if(CMD_Commit==1'b1 && CMD_Type==8'hD0 && CMD_Data==8'h11) begin
            DQ_Suspend      <= 1'b1;
        end
        else if(CMD_Commit==1'b1 && CMD_Type==8'hD0 && CMD_Data==8'h00) begin
            DQ_Suspend      <= 1'b0;
        end
    end 
    
endmodule
