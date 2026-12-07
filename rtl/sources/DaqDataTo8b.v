`timescale 1ns / 1ps

module DaqDataTo8b(
    input              clk_100,
    input              reset,
    
    input              Daq_Data_Comm,
    input      [ 63:0] Daq_Data_Value,
    
    output reg         daq_8b_commit,
    output reg [  7:0] daq_8b_value,
    
    input              clr_mem_str
);
    
    reg         state;
    reg [ 63:0] Daq_Val;
    reg [  5:0] Daq_ValCnt;
    
    wire[  7:0] Daq_Tr [0:7];
    
    
    always @(posedge clk_100) begin
        if(reset==1'b1) begin
            state         <=   1'd0;
            Daq_ValCnt    <=   6'd0;
            Daq_Val       <=  64'd0;
            daq_8b_commit <=   1'b0;
            daq_8b_value  <=   8'd0;
        end
        else if(clr_mem_str == 1'b1) begin
            state         <=   1'd0;
            Daq_ValCnt    <=   6'd0;
            Daq_Val       <=  64'd0;
            daq_8b_commit <=   1'b0;
            daq_8b_value  <=   8'd0;
        end
        else if(state==1'd0 && Daq_Data_Comm==1'b1) begin
            state         <= 1'd1;
            Daq_Val       <= Daq_Data_Value;
        end
        else if(state==1'd0 && Daq_Data_Comm==1'b0) begin
            state         <= 1'd0;
        end
        
        else if(state==1'd1 && Daq_ValCnt < 6'd8) begin            
            daq_8b_commit <= 1'b1;
            daq_8b_value  <= Daq_Tr[Daq_ValCnt];
            Daq_ValCnt    <= Daq_ValCnt + 6'd1;
            state         <=   1'd1;
        end
        else if(state==1'd1 && Daq_ValCnt == 6'd8) begin
            daq_8b_commit <=   1'b0;
            daq_8b_value  <=   8'd0;
            Daq_ValCnt    <=   6'd0;
            Daq_Val       <=  64'd0;
            state         <=   1'd0;
        end
    end
    
    
    assign Daq_Tr[0]=Daq_Val[63:56];
    assign Daq_Tr[1]=Daq_Val[55:48];
    assign Daq_Tr[2]=Daq_Val[47:40];
    assign Daq_Tr[3]=Daq_Val[39:32];
    assign Daq_Tr[4]=Daq_Val[31:24];
    assign Daq_Tr[5]=Daq_Val[23:16];
    assign Daq_Tr[6]=Daq_Val[15: 8];
    assign Daq_Tr[7]=Daq_Val[ 7: 0];
    
endmodule
