`timescale 1ns / 1ps

module Data128bEnqueur(
        input              clk_100,
        input              reset,
        
        input              data_128b_commit,
        input      [127:0] data_128b_value,
        
        output reg         wr_cdc_128_src_snd,
        output reg [127:0] wr_cdc_128_src_dat/*,
        input              wr_cdc_128_src_fre*/
    );
    
    reg clr;
    
    
    /*always @(posedge clk_100) begin
        if(reset==1'b1) begin
            wr_fifo_128_wr_en   <=   1'd0;
            wr_fifo_128_wr_data <= 128'd0;
            clr                 <=   1'b0;
        end
        else if(data_128b_commit==1'b1 && wr_fifo_128_wr_dc<4'd15) begin
           wr_fifo_128_wr_en    <=   1'b1;
           wr_fifo_128_wr_data  <= data_128b_value;
           clr                  <=   1'b1;
        end
        else if(clr==1'b1) begin
            wr_fifo_128_wr_en   <=   1'd0;
            wr_fifo_128_wr_data <= 128'd0;
            clr                 <=   1'b0;
        end
    end*/
    
    always @(posedge clk_100) begin
        if(reset==1'b1) begin
            wr_cdc_128_src_snd  <=   1'd0;
            wr_cdc_128_src_dat  <= 128'd0;
            clr                 <=   1'b0;
        end
        else if(data_128b_commit==1'b1) begin
           wr_cdc_128_src_snd  <=   1'b1;
           wr_cdc_128_src_dat  <= data_128b_value;
           clr                 <=   1'b1;
        end
        else if(clr==1'b1) begin
            wr_cdc_128_src_snd <=   1'd0;
            wr_cdc_128_src_dat <= 128'd0;
            clr                <=   1'b0;
        end
    end
    
    
    
endmodule
