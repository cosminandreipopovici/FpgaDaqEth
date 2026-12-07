`timescale 1ns / 1ps

module Data8b2Data128bEnqueuer(
        input              clk_100,
        input              reset,
        
        input              daq_8b_commit,
        input      [  7:0] daq_8b_value,
        
        output reg         data_128b_commit,
        output reg [127:0] data_128b_value,
        
        input clr_mem_str
    );
    
    reg [  3:0] pack_cnt;
    reg [127:0] val128b;
    
    always @(posedge clk_100) begin
        if(reset == 1'b1) begin
            data_128b_commit <=   1'd0;
            data_128b_value  <= 128'd0;
            pack_cnt         <=   4'd0;
            val128b          <= 128'd0;
        end
        
        else if(clr_mem_str == 1'b1) begin
            data_128b_commit <=   1'd0;
            data_128b_value  <= 128'd0;
            pack_cnt         <=   4'd0;
            val128b          <= 128'd0;
        end
        
        else if(daq_8b_commit==1'b0                   ) begin data_128b_commit <= 1'b0;                                                                               end
        else if(daq_8b_commit==1'b1 && pack_cnt==4'd0 ) begin val128b[127:120] <= daq_8b_value; pack_cnt<=4'd1;  data_128b_commit <= 1'b0; data_128b_value <= 128'd0; end
        else if(daq_8b_commit==1'b1 && pack_cnt==4'd1 ) begin val128b[119:112] <= daq_8b_value; pack_cnt<=4'd2;  data_128b_commit <= 1'b0; data_128b_value <= 128'd0; end
        else if(daq_8b_commit==1'b1 && pack_cnt==4'd2 ) begin val128b[111:104] <= daq_8b_value; pack_cnt<=4'd3;  data_128b_commit <= 1'b0; data_128b_value <= 128'd0; end
        else if(daq_8b_commit==1'b1 && pack_cnt==4'd3 ) begin val128b[103: 96] <= daq_8b_value; pack_cnt<=4'd4;  data_128b_commit <= 1'b0; data_128b_value <= 128'd0; end   
        else if(daq_8b_commit==1'b1 && pack_cnt==4'd4 ) begin val128b[ 95: 88] <= daq_8b_value; pack_cnt<=4'd5;  data_128b_commit <= 1'b0; data_128b_value <= 128'd0; end
        else if(daq_8b_commit==1'b1 && pack_cnt==4'd5 ) begin val128b[ 87: 80] <= daq_8b_value; pack_cnt<=4'd6;  data_128b_commit <= 1'b0; data_128b_value <= 128'd0; end
        else if(daq_8b_commit==1'b1 && pack_cnt==4'd6 ) begin val128b[ 79: 72] <= daq_8b_value; pack_cnt<=4'd7;  data_128b_commit <= 1'b0; data_128b_value <= 128'd0; end
        else if(daq_8b_commit==1'b1 && pack_cnt==4'd7 ) begin val128b[ 71: 64] <= daq_8b_value; pack_cnt<=4'd8;  data_128b_commit <= 1'b0; data_128b_value <= 128'd0; end
        else if(daq_8b_commit==1'b1 && pack_cnt==4'd8 ) begin val128b[ 63: 56] <= daq_8b_value; pack_cnt<=4'd9;  data_128b_commit <= 1'b0; data_128b_value <= 128'd0; end
        else if(daq_8b_commit==1'b1 && pack_cnt==4'd9 ) begin val128b[ 55: 48] <= daq_8b_value; pack_cnt<=4'd10; data_128b_commit <= 1'b0; data_128b_value <= 128'd0; end
        else if(daq_8b_commit==1'b1 && pack_cnt==4'd10) begin val128b[ 47: 40] <= daq_8b_value; pack_cnt<=4'd11; data_128b_commit <= 1'b0; data_128b_value <= 128'd0; end
        else if(daq_8b_commit==1'b1 && pack_cnt==4'd11) begin val128b[ 39: 32] <= daq_8b_value; pack_cnt<=4'd12; data_128b_commit <= 1'b0; data_128b_value <= 128'd0; end
        else if(daq_8b_commit==1'b1 && pack_cnt==4'd12) begin val128b[ 31: 24] <= daq_8b_value; pack_cnt<=4'd13; data_128b_commit <= 1'b0; data_128b_value <= 128'd0; end
        else if(daq_8b_commit==1'b1 && pack_cnt==4'd13) begin val128b[ 23: 16] <= daq_8b_value; pack_cnt<=4'd14; data_128b_commit <= 1'b0; data_128b_value <= 128'd0; end
        else if(daq_8b_commit==1'b1 && pack_cnt==4'd14) begin val128b[ 15:  8] <= daq_8b_value; pack_cnt<=4'd15; data_128b_commit <= 1'b0; data_128b_value <= 128'd0; end
        else if(daq_8b_commit==1'b1 && pack_cnt==4'd15) begin 
            data_128b_commit <= 1'b1;
            data_128b_value  <= {val128b[127:8],daq_8b_value};
            pack_cnt         <= 4'd0;
        end 
    end
    
endmodule
