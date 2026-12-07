`timescale 1ns / 1ps

module TimestampManager(
    input         ts_clk,
    input         ts_res,
    
    input         DAQ_Started,
    input         DAQ_Stopped,
    
    input         DAQ_ToPcRam_Started,
    input         DAQ_ToPcRam_Stopped,
    
    output [31:0] DAQ_US_TS
    
    
    );
    
    reg [31:0] Us_Timestamp;
    reg [ 6:0] Us_Cnt;
    reg        Us_Ticking;
    
    always @(posedge ts_clk) begin
        if(ts_res==1'b1) begin
            Us_Ticking   <=  1'd0;
        end
        else if(DAQ_Started==1'b1 || DAQ_ToPcRam_Started==1'b1) begin
            Us_Ticking  <=  1'b1;
        end
        else if(DAQ_Stopped==1'b1 || DAQ_ToPcRam_Stopped==1'b1) begin
            Us_Ticking  <=  1'b0;
        end
    end
    
    always @(posedge ts_clk) begin
        if(ts_res == 1'b1) begin
            Us_Timestamp <= 32'd0;
            Us_Cnt       <=  7'd0;
            
        end
        
        else if(DAQ_Started==1'b1 || DAQ_ToPcRam_Started==1'b1) begin
            Us_Timestamp <= 32'd0;
            Us_Cnt       <=  7'd0;
        end
        else if(DAQ_Stopped==1'b1 || DAQ_ToPcRam_Stopped==1'b1) begin
            Us_Timestamp <= 32'd0;
            Us_Cnt       <=  7'd0;
        end
        
        else if(Us_Ticking == 1'b1 && (Us_Cnt>= 7'd0 && Us_Cnt<=7'd98)) begin
            Us_Cnt       <= Us_Cnt + 7'd1;
        end
        else if(Us_Ticking == 1'b1 && (Us_Cnt == 7'd99)) begin
            Us_Cnt       <= 7'd0;
            Us_Timestamp <= Us_Timestamp + 32'd1;
        end
    end
    
    assign DAQ_US_TS = Us_Timestamp;
    
    
endmodule
