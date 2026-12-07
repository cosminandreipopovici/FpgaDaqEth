`timescale 1ns / 1ps

module WrFifoEnquer(
        input               clk_100,
        input               reset,
        
        input               DAQ_Enabled,
        input               DAQ_ToPcRam_Enabled,
        
        input       [ 31:0] dio_inputs,
                      
        input       [ 31:0] DAQ_US_TS, 
        
        output reg          Daq_Data_Comm,
        output reg  [ 63:0] Daq_Data_Value,
        
        output reg          Daq_Data_Comm_ToPcRam,
        output reg  [ 63:0] Daq_Data_Value_ToPcRam,
        
        input               DQ_Suspend,
        
        output      [ 31:0] Daq_Current_Value        
    );
    
    reg          wr_fifo_wr_clr;
    
    reg  [ 31:0] Daq_Curr_Value;  
    reg  [ 31:0] Daq_Hold_Value;

    always @(posedge clk_100) begin
        if(reset==1'b1) begin
            Daq_Curr_Value <=  32'd0;
        end
        else begin
            Daq_Curr_Value <= dio_inputs;
        end
    end
    
    assign Daq_Current_Value = dio_inputs;
        
    always @(posedge clk_100) begin
        if(reset == 1'b1) begin
            Daq_Hold_Value         <=  32'd0;
            Daq_Data_Comm          <=   1'd0;
            Daq_Data_Value         <=  64'd0; 
            Daq_Data_Comm_ToPcRam  <=   1'd0;
            Daq_Data_Value_ToPcRam <=  64'd0;
            wr_fifo_wr_clr         <=   1'b0;        
        end
        
        else if(wr_fifo_wr_clr == 1'b1) begin
            Daq_Data_Comm          <=   1'd0;
            Daq_Data_Value         <=  64'd0;
            Daq_Data_Comm_ToPcRam  <=   1'd0;
            Daq_Data_Value_ToPcRam <=  64'd0;  
            wr_fifo_wr_clr         <=   1'b0;
        end 
        
        else if(Daq_Curr_Value!=Daq_Hold_Value && DAQ_Enabled==1'b1 && DQ_Suspend==1'b0) begin
            Daq_Data_Comm  <=   1'b1;
            Daq_Data_Value <=   {DAQ_US_TS, Daq_Curr_Value[7:0], Daq_Curr_Value[15:8], Daq_Curr_Value[23:16], Daq_Curr_Value[31:24]};
            wr_fifo_wr_clr <=   1'b1;
            Daq_Hold_Value <=   Daq_Curr_Value;
        end
        
        else if(Daq_Curr_Value!=Daq_Hold_Value && DAQ_ToPcRam_Enabled==1'b1) begin
            Daq_Data_Comm_ToPcRam  <=   1'b1;
            Daq_Data_Value_ToPcRam <=  {DAQ_US_TS, Daq_Curr_Value[7:0], Daq_Curr_Value[15:8], Daq_Curr_Value[23:16], Daq_Curr_Value[31:24]};
            wr_fifo_wr_clr         <=   1'b1;
            Daq_Hold_Value         <=   Daq_Curr_Value;
        end
                 
    end
endmodule
