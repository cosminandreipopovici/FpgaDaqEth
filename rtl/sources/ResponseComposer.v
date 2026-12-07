`timescale 1ns / 1ps

module ResponseComposer(
    input              clk,
    input              reset,
    
    input              udp_outisempty,

    input              RF_REPLY_Commit,
    input [  7:0]      RF_REPLY_Type,
    input [ 39:0]      RF_REPLY_Data,
    
    input              DQ_REPLY_Commit,
    
    output reg         wr_cdc_8_src_snd,
    output reg [  7:0] wr_cdc_8_src_dat,
    input              wr_cdc_8_src_fre,
               
    input              rd_cdc_128_dst_vld,
    input      [127:0] rd_cdc_128_dst_dat,
    
    input              DAQ_Enabled,
    input              DAQ_Started,
    input              DAQ_Stopped,
    
    input              DAQ_ToPcRam_Enabled,
    
    input              Daq_Data_Comm_ToPcRam,
    input      [ 63:0] Daq_Data_Value_ToPcRam,
    
    input              mem_full,
    input              mem_read_complete,

    output reg [  7:0] UDP_TxData,
    output reg         UDP_TxValid,
    input              UDP_TxReady,
    output reg         UDP_TxLast,
    
    output             REP_Busy,
    input      [ 31:0] Daq_Hold_Value,
    
    input      [ 27:0] wr_addr_out,
    input      [ 27:0] rd_addr_out,
    
    input              Daq_Suspend,
    
    input      [ 31:0] dio_inputs,
    
    input              clr_mem_str
);
    
    localparam RF_LENGTH_POS   = 10'd6;
    localparam SP_LENGTH_POS   = 10'd41;
    localparam DQ_LENGTH_POS_0 = 10'd15;
    localparam DQ_LENGTH_POS_1 = 10'd514;
    localparam DQ_LENGTH_POS_2 = 10'd9;

    localparam RF_LENGTH       = 10'd8;
    localparam SP_LENGTH       = 10'd43;
    localparam DQ_LENGTH_0     = 10'd16;
    localparam DQ_LENGTH_1     = 10'd516; //lengths might be optimized
    localparam DQ_LENGTH_2     = 10'd10;

    localparam DAQ_READ_OFF    = 8'h10;
    localparam DAQ_READ_ON     = 8'h20;
    
    integer i;
    //integer j;
    
    reg [ 9:0]  rep_length;
    //reg [7:0] rep_result;
    reg [ 7:0]  rep_response [0:517];
    
    reg [ 9:0]  rep_cnt;
    reg         rep_sending;
    reg         rep_clearall;
    
    reg [ 7:0]  Daq_Buffer [0:511];
    reg [ 9:0]  Daq_Buffer_Cnt;
    
    reg [ 5:0]  Daq_Cnt;
    reg         Daq_Full;
    reg [ 3:0]  Daq_State;
    reg         Daq_HasStopped;

    reg          Daq_Clear;
    
    wire [  7:0] ACQ_Status;

    wire [  7:0] Daq_Hold_Val_wires [0:3];
    wire [  7:0] Daq_DioInputs_wires [0:3];

    //reg          msg_ctrl;
    
    //reg  [127:0] rd_cdc_128_dst_dat_hold;
    
    
    assign REP_Busy=rep_sending;
    
    always @(posedge clk)
    begin
        if(reset==1'b1) begin            
            rep_length   <= 10'd0;

            for(i=0;i<518;i=i+1) begin rep_response[i]<=8'h00; end
            
            rep_cnt      <= 10'd0;
            rep_sending  <=  1'd0;
            rep_clearall <=  1'd0;
            
            UDP_TxData   <=  8'd0;
            UDP_TxValid  <=  1'd0;
            UDP_TxLast   <=  1'd0;

            Daq_Clear    <=  1'd0;
            
        end
        else if(rep_clearall==1'b1) begin
            rep_length   <= 10'd0;

            //for(i=0;i<518;i=i+1) begin rep_response[i]<=8'h00; end
            
            rep_cnt      <= 10'd0;
            rep_sending  <=  1'd0;
            rep_clearall <=  1'd0;
            
            UDP_TxData   <=  8'd0;
            UDP_TxValid  <=  1'd0;
            UDP_TxLast   <=  1'd0;
            //udp_tx_led   <=  1'd0;  
            
            Daq_Clear    <=  1'd0;
        end
        
        //getting response payload
        else if(rep_sending==1'b0 && RF_REPLY_Commit==1'b1) begin
            rep_length        <= RF_LENGTH;
            rep_response[0]   <= RF_REPLY_Type;
            for(i=1;i<=5;i=i+1) begin rep_response[i]<=RF_REPLY_Data[(8*(i-1)) +: 8]; end
            rep_response[RF_LENGTH_POS] <= RF_LENGTH;
            rep_sending       <= 1'b1;
        end

        //Sending Daq Statuses and Data to PC if DAQ is Enabled (while recording)
        else if(rep_sending==1'b0 && DQ_REPLY_Commit==1'b1 && DAQ_Enabled == 1'b1/* && Daq_Full==1'b0*/) begin        
            
            rep_length                      <= DQ_LENGTH_0;
            rep_response[0]                 <= (~8'hD9);
            rep_response[1]                 <= ACQ_Status;
            
            for(i=2;i<=5;i=i+1)  begin rep_response[i] <= Daq_Hold_Val_wires[i-2]; end 
            //for(i=6;i<=33;i=i+1) begin rep_response[i] <= 8'h00; end
            
            rep_response[6]                <= {4'd0,wr_addr_out[27:24]};
            rep_response[7]                <=       wr_addr_out[23:16];
            rep_response[8]                <=       wr_addr_out[15:08];
            rep_response[9]                <=       wr_addr_out[07:00];
            
            rep_response[10]                <= {4'd0,rd_addr_out[27:24]};
            rep_response[11]                <=       rd_addr_out[23:16];
            rep_response[12]                <=       rd_addr_out[15:08];
            rep_response[13]                <=       rd_addr_out[07:00];
            
            rep_response[14]                <= {4'd0,Daq_State};
            
            rep_response[DQ_LENGTH_POS_0]   <= DQ_LENGTH_0;
            
            rep_sending       <= 1'b1;
        end
        
        else if(rep_sending==1'b0 && DQ_REPLY_Commit==1'b1 && DAQ_Enabled == 1'b0/* && Daq_Full==1'b0*/) begin         
            
            rep_length                      <= DQ_LENGTH_0;
            rep_response[0]                 <= (~8'hD9);
            rep_response[1]                 <= ACQ_Status;
            
            for(i=2;i<=5;i=i+1)  begin rep_response[i] <= Daq_DioInputs_wires[i-2]; end 
            for(i=6;i<=14;i=i+1) begin rep_response[i] <= 8'h00; end
            
            rep_response[DQ_LENGTH_POS_0]   <= DQ_LENGTH_0;
            
            rep_sending       <= 1'b1;
        end
        
        else if(rep_sending==1'b0 && Daq_Full==1'b1) begin
            rep_length                      <= DQ_LENGTH_1;
            rep_response[0]                 <= (~8'hD8);
            
            for(i=1;i<=512;i=i+1) begin rep_response[i]<=Daq_Buffer[i-1]; end
            
            rep_response[513]               <= {7'd0, (rd_addr_out == (wr_addr_out-28'd8))};
            rep_response[DQ_LENGTH_POS_1]   <= DQ_LENGTH_1[ 9:8];
            rep_response[DQ_LENGTH_POS_1+1] <= DQ_LENGTH_1[ 7:0];
            
            rep_sending       <= 1'b1;
            Daq_Clear         <= 1'b1;
        end
        
        else if(rep_sending==1'b0 && DAQ_ToPcRam_Enabled==1'b1 && Daq_Data_Comm_ToPcRam == 1'b1) begin
            rep_length                      <= DQ_LENGTH_2;
            rep_response[0]                 <= (~8'hD7);
            
            rep_response[1]                 <= Daq_Data_Value_ToPcRam[31:24];
            rep_response[2]                 <= Daq_Data_Value_ToPcRam[23:16];
            rep_response[3]                 <= Daq_Data_Value_ToPcRam[15: 8];
            rep_response[4]                 <= Daq_Data_Value_ToPcRam[ 7: 0];
            
            rep_response[5]                 <= Daq_Data_Value_ToPcRam[63:56];
            rep_response[6]                 <= Daq_Data_Value_ToPcRam[55:48];
            rep_response[7]                 <= Daq_Data_Value_ToPcRam[47:40];
            rep_response[8]                 <= Daq_Data_Value_ToPcRam[39:32];
           
            rep_response[DQ_LENGTH_POS_2]   <= DQ_LENGTH_2;
            
            rep_sending       <= 1'b1;
        end

        //sending      
        else if(rep_sending==1'b1 && UDP_TxReady==1'b1 && rep_cnt<(rep_length-1)) begin 
            UDP_TxValid   <= 1'b1; 
            UDP_TxLast    <= 1'b0;
            UDP_TxData    <= rep_response[rep_cnt];
            //rep_response[rep_length-1] <= rep_response[rep_length-1] ^ rep_response[rep_cnt];
            rep_cnt       <= rep_cnt+1;
        end
        else if(rep_sending==1'b1 && UDP_TxReady==1'b1 && rep_cnt==(rep_length-1)) begin
            UDP_TxValid   <= 1'b1;
            UDP_TxLast    <= 1'b1;
            UDP_TxData    <= rep_response[rep_cnt];
            rep_clearall  <= 1'b1;
        end
    end
    
    localparam R_CMD_CLMM = 8'h90;
    localparam R_CMD_READ = 8'h91;

    localparam DS_W_DAQ_START = 4'd0;
    localparam DS_W_DAQ_STOP  = 4'd1;
    localparam DS_RD_128_B_WS = 4'd2;
    localparam DS_W_RDDC_NOT0 = 4'd3;
    localparam DS_DQ_128_B_W  = 4'd4;
    localparam DS_WDQ_128_B_W = 4'd5;
    localparam DS_WP_SEND_111 = 4'd6;
    localparam DS_WP_SEND_222 = 4'd7;
    localparam DS_WP_SEND_333 = 4'd8;
    localparam DS_WP_SEND_444 = 4'd9;
    localparam DS_CLEAR_MEMOR = 4'd10;
    //localparam DS_CLR_MEM_DON = 4'd10;

    always @(posedge clk) begin
        if(reset == 1'b1) begin
            
            wr_cdc_8_src_snd  <=  1'd0;
            wr_cdc_8_src_dat  <=  8'd0;          
            for(i=0;i<512;i=i+1) begin Daq_Buffer[i] <= 8'd0; end
            Daq_Buffer_Cnt    <= 10'd0;        
            Daq_Full          <=  1'd0;
            Daq_Cnt           <=  6'd0;           
            Daq_HasStopped    <=  1'd0;
            //Daq_Transfer      <= DAQ_READ_ON;            
            //rd_cdc_128_dst_dat_hold <= 128'd0;
            Daq_State         <=  DS_W_DAQ_START;

        end

        else if(clr_mem_str == 1'b1) begin
            wr_cdc_8_src_snd  <= 1'b1;
            wr_cdc_8_src_dat  <= R_CMD_CLMM;
            //for(i=0;i<512;i=i+1) begin Daq_Buffer[i] <= 8'd0; end
            Daq_Buffer_Cnt    <= 10'd0;           
            Daq_Full          <=  1'd0;
            Daq_Cnt           <=  6'd0;
            Daq_HasStopped    <=  1'd0;          
            //rd_cdc_128_dst_dat_hold <= 128'd0;
            Daq_State         <= DS_CLEAR_MEMOR;

        end
        
        else if(Daq_State == DS_CLEAR_MEMOR) begin
            wr_cdc_8_src_snd  <=  1'd0;
            wr_cdc_8_src_dat  <=  8'd0;                   
            Daq_State         <=  DS_W_DAQ_START;
        end

        else if(Daq_State == DS_W_DAQ_START && DAQ_Started==1'd0) begin
            Daq_State         <= DS_W_DAQ_START;
        end
        else if(Daq_State == DS_W_DAQ_START && DAQ_Started==1'd1) begin
            Daq_State         <= DS_W_DAQ_STOP;
        end

        else if(Daq_State == DS_W_DAQ_STOP && (mem_full==1'b0 && Daq_Suspend==1'b0)) begin
            Daq_State         <= DS_W_DAQ_STOP;
        end
        else if(Daq_State == DS_W_DAQ_STOP && (mem_full==1'b1 || Daq_Suspend==1'b1)) begin
            //Daq_Transfer      <= DAQ_READ_ON;
            Daq_HasStopped    <= 1'b1;
            Daq_State         <= DS_RD_128_B_WS;
        end     

        else if(Daq_State == DS_RD_128_B_WS && (Daq_Cnt <= 6'd31 &&  mem_read_complete == 1'b0)) begin
            wr_cdc_8_src_snd  <= 1'b1;
            wr_cdc_8_src_dat  <= R_CMD_READ;
            Daq_Cnt           <= Daq_Cnt + 6'd1;
            Daq_State         <= DS_W_RDDC_NOT0;
        end
        else if(Daq_State == DS_RD_128_B_WS && ( Daq_Cnt == 6'd32 || mem_read_complete == 1'b1)) begin
            //Daq_Full          <= 1'b1;
            Daq_State         <= DS_WP_SEND_444;    //111
        end

        else if(Daq_State == DS_WP_SEND_444 && udp_outisempty == 1'b0) begin
            Daq_State         <= DS_WP_SEND_444;
        end
        else if(Daq_State == DS_WP_SEND_444 && udp_outisempty == 1'b1) begin
            Daq_Full          <= 1'b1;
            Daq_State         <= DS_WP_SEND_111;
        end

        else if(Daq_State == DS_W_RDDC_NOT0 && rd_cdc_128_dst_vld == 1'b0) begin
            wr_cdc_8_src_snd  <= 1'b0;
            wr_cdc_8_src_dat  <= 8'd0;
            Daq_State         <= DS_W_RDDC_NOT0;
        end
        //last condition may not be the best approach
        else if(Daq_State == DS_W_RDDC_NOT0 && rd_cdc_128_dst_vld == 1'b1) begin
            wr_cdc_8_src_snd  <= 1'b0;
            wr_cdc_8_src_dat  <= 8'd0;
            Daq_Buffer[Daq_Buffer_Cnt + 10'd0 ] <= rd_cdc_128_dst_dat[127:120];
            Daq_Buffer[Daq_Buffer_Cnt + 10'd1 ] <= rd_cdc_128_dst_dat[119:112];
            Daq_Buffer[Daq_Buffer_Cnt + 10'd2 ] <= rd_cdc_128_dst_dat[111:104];
            Daq_Buffer[Daq_Buffer_Cnt + 10'd3 ] <= rd_cdc_128_dst_dat[103: 96];
            Daq_Buffer[Daq_Buffer_Cnt + 10'd4 ] <= rd_cdc_128_dst_dat[ 95: 88];
            Daq_Buffer[Daq_Buffer_Cnt + 10'd5 ] <= rd_cdc_128_dst_dat[ 87: 80];
            Daq_Buffer[Daq_Buffer_Cnt + 10'd6 ] <= rd_cdc_128_dst_dat[ 79: 72];
            Daq_Buffer[Daq_Buffer_Cnt + 10'd7 ] <= rd_cdc_128_dst_dat[ 71: 64];
            Daq_Buffer[Daq_Buffer_Cnt + 10'd8 ] <= rd_cdc_128_dst_dat[ 63: 56];
            Daq_Buffer[Daq_Buffer_Cnt + 10'd9 ] <= rd_cdc_128_dst_dat[ 55: 48];
            Daq_Buffer[Daq_Buffer_Cnt + 10'd10] <= rd_cdc_128_dst_dat[ 47: 40];
            Daq_Buffer[Daq_Buffer_Cnt + 10'd11] <= rd_cdc_128_dst_dat[ 39: 32];
            Daq_Buffer[Daq_Buffer_Cnt + 10'd12] <= rd_cdc_128_dst_dat[ 31: 24];
            Daq_Buffer[Daq_Buffer_Cnt + 10'd13] <= rd_cdc_128_dst_dat[ 23: 16];
            Daq_Buffer[Daq_Buffer_Cnt + 10'd14] <= rd_cdc_128_dst_dat[ 15:  8];
            Daq_Buffer[Daq_Buffer_Cnt + 10'd15] <= rd_cdc_128_dst_dat[  7:  0];
            Daq_Buffer_Cnt                      <= Daq_Buffer_Cnt + 10'd16;
            Daq_State                           <= DS_RD_128_B_WS; 
            //rd_cdc_128_dst_dat_hold             <= rd_cdc_128_dst_dat;
        end       

        else if(Daq_State == DS_WP_SEND_111 && Daq_Clear == 1'b1) begin
            Daq_Full  <= 1'b0;
            Daq_State <= DS_WP_SEND_222;         
        end
        
        else if(Daq_State == DS_WP_SEND_111 && Daq_Clear == 1'b0) begin
            Daq_State <= DS_WP_SEND_111;
        end
        
        else if(Daq_State == DS_WP_SEND_222 && rep_sending==1'b0 ) begin
            Daq_State <= DS_WP_SEND_333;
        end
        else if(Daq_State == DS_WP_SEND_222  && rep_sending==1'b1) begin
            Daq_State <= DS_WP_SEND_222;
        end

        else if(Daq_State == DS_WP_SEND_333 && rd_addr_out < wr_addr_out) begin
            wr_cdc_8_src_snd  <=  1'd0;
            wr_cdc_8_src_dat  <=  8'd0;
            for(i=0;i<512;i=i+1) begin Daq_Buffer[i] <= 8'd0; end
            Daq_Buffer_Cnt    <= 10'd0;  
            Daq_Full          <=  1'd0;
            Daq_Cnt           <=  6'd0;
            Daq_State         <=  DS_RD_128_B_WS;
            Daq_HasStopped    <=  1'd0;
        end
        
        else if(Daq_State == DS_WP_SEND_333 && rd_addr_out >= wr_addr_out) begin
            wr_cdc_8_src_snd  <=  1'd0;
            wr_cdc_8_src_dat  <=  8'd0;
            for(i=0;i<512;i=i+1) begin Daq_Buffer[i] <= 8'd0; end
            Daq_Buffer_Cnt    <= 10'd0;  
            Daq_Full          <=  1'd0;
            Daq_Cnt           <=  6'd0; 
            Daq_State         <=  DS_W_DAQ_START;
            Daq_HasStopped    <=  1'd0;
        end
    end
        
    //assign udp_tx_led = rep_sending;

    assign ACQ_Status = (mem_read_complete == 1'b1)?(8'h04):
                        ((Daq_HasStopped   == 1'b1)?(8'h03):
                        ((Daq_Suspend      == 1'b1)?(8'h02):
                        ((DAQ_Enabled      == 1'b1)?(8'h01):
                        (8'h00))));
                        

    
    assign Daq_Hold_Val_wires[0] = Daq_Hold_Value[ 31: 24];
    assign Daq_Hold_Val_wires[1] = Daq_Hold_Value[ 23: 16];
    assign Daq_Hold_Val_wires[2] = Daq_Hold_Value[ 15:  8];
    assign Daq_Hold_Val_wires[3] = Daq_Hold_Value[  7:  0];
    
    assign Daq_DioInputs_wires[0] = dio_inputs[ 31: 24];
    assign Daq_DioInputs_wires[1] = dio_inputs[ 23: 16];
    assign Daq_DioInputs_wires[2] = dio_inputs[ 15:  8];
    assign Daq_DioInputs_wires[3] = dio_inputs[  7:  0];

endmodule
