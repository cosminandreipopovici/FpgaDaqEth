`timescale 1ns / 1ps

module RegisterFile(
    input             clk,
    input             reset,
    
    input             CMD_Commit,
    input      [ 7:0] CMD_Type,
    input      [39:0] CMD_Data,
    
    output reg        RF_REPLY_Commit,
    output reg [ 7:0] RF_REPLY_Type,
    output reg [39:0] RF_REPLY_Data,
    input             REP_Busy,
    
    output            DAQ_Enabled,    
    output            DAQ_Started,
    output            DAQ_Stopped,
    
    output            DAQ_ToPcRam_Enabled,
    output            DAQ_ToPcRam_Started,
    output            DAQ_ToPcRam_Stopped,
    
    input             mem_full,
    
    output reg        clr_mem_str,
    
    output     [31:0] dio_directions,
    output     [31:0] dio_outputs,
    output     [31:0] dio_inputs_filter,
    
    output     [31:0] dio_neg_mask,
    output     [31:0] dio_and_mask,
    output     [31:0] dio_or_mask,
    output     [31:0] dio_xor_mask,
    
    output     [ 7:0] dio_and_adr,
    output     [ 7:0] dio_or_adr,
    output     [ 7:0] dio_xor_adr,
    
    input      [31:0] pwm_31,
    input      [31:0] pwm_30,
    input      [31:0] pwm_29,
    input      [31:0] pwm_28,
    input      [31:0] pwm_27,
    input      [31:0] pwm_26,
    input      [31:0] pwm_25,
    input      [31:0] pwm_24,
    input      [31:0] pwm_23,
    input      [31:0] pwm_22,
    input      [31:0] pwm_21,
    input      [31:0] pwm_20,
    input      [31:0] pwm_19,
    input      [31:0] pwm_18,
    input      [31:0] pwm_17,
    input      [31:0] pwm_16,
    input      [31:0] pwm_15,
    input      [31:0] pwm_14,
    input      [31:0] pwm_13,
    input      [31:0] pwm_12,
    input      [31:0] pwm_11,
    input      [31:0] pwm_10,
    input      [31:0] pwm_09,
    input      [31:0] pwm_08,
    input      [31:0] pwm_07,
    input      [31:0] pwm_06,
    input      [31:0] pwm_05,
    input      [31:0] pwm_04,
    input      [31:0] pwm_03,
    input      [31:0] pwm_02,
    input      [31:0] pwm_01,
    input      [31:0] pwm_00,
    
    output            dbg_00
    
    );
    
    localparam REG_IDENTITY_ADDRESS  =  4'd0;
    localparam REG_IDENTITY_RESETVAL = 32'hCA_E3_49_53;
    
    localparam REG_VERSION_ADDRESS   =  4'd1;
    localparam REG_VERSION_RESETVAL  = 32'h00_01_00_C0;
    
    localparam REG_DAQPARM_ADDRESS   =  4'd2;
    localparam REG_DAQPARM_RESETVAL  = 32'h00_00_00_07;
    
    localparam REG_DIODIRE_ADDRESS   =  4'd3;
    localparam REG_DIODIRE_RESETVAL  = 32'h00_00_00_00;
    
    localparam REG_DIOOUTP_ADDRESS   =  4'd4;
    localparam REG_DIOOUTP_RESETVAL  = 32'h00_00_00_00;
    
    
    localparam REG_DAQFILT_ADDRESS   =  4'd5;
    localparam REG_DAQFILT_RESETVAL  = 32'h00_00_00_00;
    
    
    localparam REG_NEGMASK_ADDRESS   =  4'd6;
    localparam REG_NEGMASK_RESETVAL  = 32'h00_00_00_00;
    
    localparam REG_MANDMSK_ADDRESS   =  4'd7;
    localparam REG_MANDMSK_RESETVAL  = 32'h00_00_00_00;
    
    localparam REG_MOORMSK_ADDRESS   =  4'd8;
    localparam REG_MOORMSK_RESETVAL  = 32'h00_00_00_00;
    
    localparam REG_MXORMSK_ADDRESS   =  4'd9;
    localparam REG_MXORMSK_RESETVAL  = 32'h00_00_00_00;
    
    localparam REG_MOPADRS_ADDRESS   =  4'd10;
    localparam REG_MOPADRS_RESETVAL  = 32'h00_FF_FF_FF;
    
    
    //14 and 15 used for performance measurements
    //localparam REG_GENERIC_RESETVAL  = 32'h00_00_00_00;
    localparam REG_GENERIC_RESETVAL  = 32'hFF_FF_FF_FF;
    
    localparam WRITE_RIGHTS          = 16'hFF_FC;
     
    localparam FC_REQ_RF_WR = 8'hF0;
    localparam FC_RES_RF_WR = 8'h0F;
    
    localparam FC_REQ_RF_RD = 8'hF1;
    localparam FC_RES_RF_RD = 8'h0E;
    
    localparam FC_REQ_RF_RS = 8'hF2;
    localparam FC_RES_RF_RS = 8'h0D;
    
    localparam FC_REQ_RF_PW = 8'hF3;
    localparam FC_RES_RF_PW = 8'h0C;  
    
    localparam FC_REQ_RF_NW = 8'hF4;
    localparam FC_RES_RF_NW = 8'h0B;    
    
    //integer i;
    
    reg [31:0] regsfile [0:15];
    
    reg        UDP_writing;
    reg        UDP_nrwriting;
    reg        UDP_reseting;
    reg        UDP_reading;
    reg        UDP_pwming;
    reg        UDP_replying;
    
    reg [ 3:0] wr_addr;
    reg [31:0] wr_data;
    
    reg [ 4:0] pwm_addr;
    
    reg [ 3:0] nrw_addr;
    //reg [ 7:0] rd_addr;
    //reg [31:0] rd_data;
    
    reg clear_all;
    
    reg [ 3:0] resadr;
    reg [31:0] resval;
    
    //reg BytesToSend_New;
    
    reg        DaqEnHold;
    reg        DaqToPcRamEnHold;
    //reg [31:0] DaqRgHold;
    
    reg        mem_full_val;
    reg        mem_full_hold;
    reg        mem_full_clr;
    
    //reg        
    
    reg [7:0] clr_mask;
    reg       clr_clr;
    reg [2:0] clr_state;
    reg       clr_all_regs;
    
    wire [31:0] pwms [0:31];
    
    integer i;
    
    always @(posedge clk) begin
        if(reset==1'b1) begin
            RF_REPLY_Commit <=  1'd0;
            RF_REPLY_Type   <=  8'd0;
            RF_REPLY_Data   <= 40'd0;
            
            UDP_writing     <=  1'd0;
            UDP_nrwriting   <=  1'd0;
            UDP_reading     <=  1'd0;
            UDP_pwming      <=  1'd0;
            UDP_reseting    <=  1'd0;
            UDP_replying    <=  1'd0;
            
            wr_addr         <=  4'd0;
            nrw_addr        <=  4'd0;
            pwm_addr        <=  5'd0;
            wr_data         <= 32'd0;
 
            resadr          <=  4'd0;
            
            clear_all       <=  1'b0;
            
            regsfile[REG_IDENTITY_ADDRESS] <= REG_IDENTITY_RESETVAL;
            regsfile[REG_VERSION_ADDRESS]  <= REG_VERSION_RESETVAL;
            regsfile[REG_DAQPARM_ADDRESS]  <= REG_DAQPARM_RESETVAL;
            regsfile[REG_DIODIRE_ADDRESS]  <= REG_DIODIRE_RESETVAL;
            regsfile[REG_DIOOUTP_ADDRESS]  <= REG_DIOOUTP_RESETVAL;
            regsfile[REG_DAQFILT_ADDRESS]  <= REG_DAQFILT_RESETVAL;
            
            regsfile[REG_NEGMASK_ADDRESS]  <= REG_NEGMASK_RESETVAL;
            regsfile[REG_MANDMSK_ADDRESS]  <= REG_MANDMSK_RESETVAL;
            regsfile[REG_MOORMSK_ADDRESS]  <= REG_MOORMSK_RESETVAL;
            regsfile[REG_MXORMSK_ADDRESS]  <= REG_MXORMSK_RESETVAL;
            regsfile[REG_MOPADRS_ADDRESS]  <= REG_MOPADRS_RESETVAL;
            for(i=11;i<=15;i=i+1) begin
                regsfile[i]                <= REG_GENERIC_RESETVAL;
            end
        end
        else if(clear_all==1'b1) begin
            RF_REPLY_Commit <=  1'd0;
            RF_REPLY_Type   <=  8'd0;
            RF_REPLY_Data   <= 40'd0;
            
            UDP_writing     <=  1'd0;
            UDP_nrwriting   <=  1'd0;
            UDP_reading     <=  1'd0;
            UDP_pwming      <=  1'd0;
            UDP_reseting    <=  1'd0;
            UDP_replying    <=  1'd0;
            
            wr_addr         <=  4'd0;
            nrw_addr        <=  4'd0;
            pwm_addr        <=  5'd0;
            wr_data         <= 32'd0;
 
            resadr          <=  4'd0;
            
            clear_all       <=  1'b0;
        end
        else if(clr_all_regs == 1'b1) begin
            regsfile[REG_IDENTITY_ADDRESS] <= REG_IDENTITY_RESETVAL;
            regsfile[REG_VERSION_ADDRESS]  <= REG_VERSION_RESETVAL;
            regsfile[REG_DAQPARM_ADDRESS]  <= REG_DAQPARM_RESETVAL;
            regsfile[REG_DIODIRE_ADDRESS]  <= REG_DIODIRE_RESETVAL;
            regsfile[REG_DIOOUTP_ADDRESS]  <= REG_DIOOUTP_RESETVAL;
            regsfile[REG_DAQFILT_ADDRESS]  <= REG_DAQFILT_RESETVAL;
            regsfile[REG_NEGMASK_ADDRESS]  <= REG_NEGMASK_RESETVAL;
            regsfile[REG_MANDMSK_ADDRESS]  <= REG_MANDMSK_RESETVAL;
            regsfile[REG_MOORMSK_ADDRESS]  <= REG_MOORMSK_RESETVAL;
            regsfile[REG_MXORMSK_ADDRESS]  <= REG_MXORMSK_RESETVAL;
            regsfile[REG_MOPADRS_ADDRESS]  <= REG_MOPADRS_RESETVAL;
        end
        else if(UDP_writing   == 1'b0
             && UDP_nrwriting == 1'b0
             && UDP_reading   == 1'b0
             && UDP_pwming    == 1'b0
             && UDP_reseting  == 1'b0
             && UDP_replying  == 1'b0
            ) begin
            if(CMD_Commit==1'b1 && CMD_Type==FC_REQ_RF_WR) begin
                wr_addr          <= CMD_Data[ 3: 0];
                wr_data[31:24]   <= CMD_Data[15: 8];
                wr_data[23:16]   <= CMD_Data[23:16];
                wr_data[15: 8]   <= CMD_Data[31:24];
                wr_data[ 7: 0]   <= CMD_Data[39:32];
                UDP_writing      <= 1'b1;
            end
            if(CMD_Commit==1'b1 && CMD_Type==FC_REQ_RF_NW) begin
                nrw_addr         <= CMD_Data[ 3: 0];
                wr_data[31:24]   <= CMD_Data[15: 8];
                wr_data[23:16]   <= CMD_Data[23:16];
                wr_data[15: 8]   <= CMD_Data[31:24];
                wr_data[ 7: 0]   <= CMD_Data[39:32];
                UDP_nrwriting      <= 1'b1;
            end
            else if(CMD_Commit==1'b1 && CMD_Type==FC_REQ_RF_RS) begin
                resadr           <= CMD_Data[ 3: 0];
                UDP_reseting     <= 1'b1;
            end
            else if(CMD_Commit==1'b1 && CMD_Type==FC_REQ_RF_RD) begin
                wr_addr          <= CMD_Data[ 3: 0];
                UDP_reading      <= 1'b1;
            end
            else if(CMD_Commit==1'b1 && CMD_Type==FC_REQ_RF_PW) begin
                pwm_addr         <= CMD_Data[ 4: 0];
                UDP_pwming       <= 1'b1;
            end
            else if(CMD_Commit==1'b0 && mem_full_val==1'b1) begin
                regsfile[REG_DAQPARM_ADDRESS][   4] <= 1'b0;
            end
            else if(CMD_Commit==1'b0 && clr_clr==1'b1) begin
                regsfile[REG_DAQPARM_ADDRESS][15:8] <= 8'd0;
            end   
        end
        else if(UDP_writing==1'b1 && WRITE_RIGHTS[wr_addr]==1'b1) begin
            UDP_writing          <= 1'b0;
            regsfile[wr_addr]    <= wr_data;
            RF_REPLY_Type        <= FC_RES_RF_WR;
            RF_REPLY_Data        <= 40'd0;          
            UDP_replying         <=  1'b1;
        end
        
        else if(UDP_writing==1'b1 && WRITE_RIGHTS[wr_addr]==1'b0) begin
            UDP_writing          <= 1'b0;
            //regsfile[wr_addr]    <= wr_data;
            RF_REPLY_Type        <= FC_RES_RF_WR;
            RF_REPLY_Data        <= 40'h00_00_00_00_FA;
            UDP_replying         <=  1'b1;
        end
        else if(UDP_nrwriting==1'b1 && WRITE_RIGHTS[nrw_addr]==1'b1) begin
            regsfile[nrw_addr]   <= wr_data;
            clear_all            <= 1'b1;
        end
        else if(UDP_reseting==1'b1) begin
            UDP_reseting         <= 1'b0;
            regsfile[resadr]     <= resval;
            RF_REPLY_Type        <= FC_RES_RF_RS;
            RF_REPLY_Data        <= 40'd0;
            UDP_replying         <=  1'b1;
        end
        else if(UDP_reading==1'b1) begin
            UDP_reading          <= 1'b0;
            RF_REPLY_Type        <= FC_RES_RF_RD;
            RF_REPLY_Data[ 7: 0] <= {4'b0000,wr_addr};
            RF_REPLY_Data[15: 8] <= regsfile[wr_addr][31:24];
            RF_REPLY_Data[23:16] <= regsfile[wr_addr][23:16];
            RF_REPLY_Data[31:24] <= regsfile[wr_addr][15: 8];
            RF_REPLY_Data[39:32] <= regsfile[wr_addr][ 7: 0];
            UDP_replying         <=  1'b1;
        end
        else if(UDP_pwming==1'b1) begin
            UDP_pwming          <= 1'b0;
            RF_REPLY_Type        <= FC_RES_RF_PW;
            RF_REPLY_Data[ 7: 0] <= {3'b000,pwm_addr};
            RF_REPLY_Data[15: 8] <= pwms[pwm_addr][31:24];
            RF_REPLY_Data[23:16] <= pwms[pwm_addr][23:16];
            RF_REPLY_Data[31:24] <= pwms[pwm_addr][15: 8];
            RF_REPLY_Data[39:32] <= pwms[pwm_addr][ 7: 0];
            UDP_replying         <=  1'b1;
        end
        else if(UDP_replying==1'b1 && REP_Busy==1'b0) begin
            UDP_replying         <= 1'b0;
            RF_REPLY_Commit      <= 1'b1;
            clear_all            <= 1'b1;
        end
    end
    
    always @(posedge clk) begin
        casex({reset,clear_all,CMD_Data[ 7: 0]})
            {1'b1,1'bx,8'hxx               }:  begin resval <= REG_GENERIC_RESETVAL;  end
            {1'b0,1'b1,8'hxx               }:  begin resval <= REG_GENERIC_RESETVAL;  end
            {1'b0,1'b0,REG_IDENTITY_ADDRESS}:  begin resval <= REG_IDENTITY_RESETVAL; end
            {1'b0,1'b0,REG_VERSION_ADDRESS }:  begin resval <= REG_VERSION_RESETVAL;  end
            {1'b0,1'b0,REG_DAQPARM_ADDRESS }:  begin resval <= REG_DAQPARM_RESETVAL;  end
            {1'b0,1'b0,REG_DIODIRE_ADDRESS }:  begin resval <= REG_DIODIRE_RESETVAL;  end
            {1'b0,1'b0,REG_DIOOUTP_ADDRESS }:  begin resval <= REG_DIOOUTP_RESETVAL;  end
            {1'b0,1'b0,REG_DAQFILT_ADDRESS }:  begin resval <= REG_DAQFILT_RESETVAL;  end           
            {1'b0,1'b0,REG_NEGMASK_ADDRESS }:  begin resval <= REG_NEGMASK_RESETVAL;  end
            {1'b0,1'b0,REG_MANDMSK_ADDRESS }:  begin resval <= REG_MANDMSK_RESETVAL;  end
            {1'b0,1'b0,REG_MOORMSK_ADDRESS }:  begin resval <= REG_MOORMSK_RESETVAL;  end
            {1'b0,1'b0,REG_MXORMSK_ADDRESS }:  begin resval <= REG_MXORMSK_RESETVAL;  end
            {1'b0,1'b0,REG_MOPADRS_ADDRESS }:  begin resval <= REG_MOPADRS_RESETVAL;  end
            default                         :  begin resval <= REG_GENERIC_RESETVAL;  end
        endcase
    end

    
    always @(posedge clk) begin
        if (reset==1'b1) begin
            DaqEnHold <= 1'd0;
        end
        else begin
            DaqEnHold <= regsfile[REG_DAQPARM_ADDRESS][   4];
        end
    end
    
    always @(posedge clk) begin
        if (reset==1'b1) begin
            DaqToPcRamEnHold <= 1'd0;
        end
        else begin
            DaqToPcRamEnHold <= regsfile[REG_DAQPARM_ADDRESS][  31];
        end
    end
    
    always @(posedge clk) begin
        if(reset==1'b1) begin
            mem_full_val  <= 1'b0;
            mem_full_hold <= 1'b0;
            mem_full_clr  <= 1'b0;
        end
        else if(mem_full_clr==1'b1) begin
            mem_full_val  <= 1'b0;
            mem_full_clr  <= 1'b0;
        end
        else if(mem_full_hold==1'b0 && mem_full==1'b1) begin
            mem_full_val  <= 1'b1;
            mem_full_hold <= 1'b1;
            mem_full_clr  <= 1'b1;
        end
               
    end
    
    always @(posedge clk) begin
        if(reset == 1'b1) begin
            clr_mask     <= 8'd0;
            clr_clr      <= 1'd0;
            clr_state    <= 3'd0;
            clr_all_regs <= 1'd0;
            clr_mem_str  <= 1'd0;
        end
        else if(clr_state == 3'd0 && regsfile[REG_DAQPARM_ADDRESS][15:8]!=8'd0) begin
            clr_mask     <= regsfile[REG_DAQPARM_ADDRESS][15:8];
            clr_clr      <= 1'b0;
            clr_state    <= 3'd1;
            clr_all_regs <= 1'd0;
            clr_mem_str  <= 1'd0;
        end
        else if(clr_state == 3'd1) begin clr_state <= 3'd2; end
        else if(clr_state == 3'd2) begin clr_state <= 3'd3; end
        else if(clr_state == 3'd3) begin clr_state <= 3'd4; end
        else if(clr_state == 3'd4) begin clr_state <= 3'd5; end
        else if(clr_state == 3'd5) begin
            clr_all_regs <= clr_mask[0];
            clr_mem_str  <= clr_mask[1];
            clr_clr      <= 1'd1;
            clr_state    <= 3'd6;
        end
        else if(clr_state == 3'd6) begin
            clr_mask     <= 8'd0;
            clr_clr      <= 1'd0;
            clr_state    <= 3'd7;
            clr_all_regs <= 1'd0;
            clr_mem_str  <= 1'd0;
        end
        else if(clr_state == 3'd7) begin clr_state <= 3'd0; end
    end

        
    assign DAQ_Enabled     = regsfile[REG_DAQPARM_ADDRESS][   4];
    
    assign DAQ_Started         = (DaqEnHold == 1'b0 && regsfile[REG_DAQPARM_ADDRESS][   4]==1'b1);
    assign DAQ_Stopped         = (DaqEnHold == 1'b1 && regsfile[REG_DAQPARM_ADDRESS][   4]==1'b0);
    
    assign DAQ_ToPcRam_Enabled = regsfile[REG_DAQPARM_ADDRESS][31];
    
    assign DAQ_ToPcRam_Started = (DaqToPcRamEnHold == 1'b0 && regsfile[REG_DAQPARM_ADDRESS][  31]==1'b1);
    assign DAQ_ToPcRam_Stopped = (DaqToPcRamEnHold == 1'b1 && regsfile[REG_DAQPARM_ADDRESS][  31]==1'b0);
    
    assign dio_directions      = regsfile[REG_DIODIRE_ADDRESS];
    assign dio_outputs         = regsfile[REG_DIOOUTP_ADDRESS];
    assign dio_inputs_filter   = regsfile[REG_DAQFILT_ADDRESS];
    
    assign dio_neg_mask        = regsfile[REG_NEGMASK_ADDRESS];
    
    assign dio_and_mask = regsfile[REG_MANDMSK_ADDRESS];
    assign dio_or_mask  = regsfile[REG_MOORMSK_ADDRESS];
    assign dio_xor_mask = regsfile[REG_MXORMSK_ADDRESS];
    
    assign dio_and_adr  = regsfile[REG_MOPADRS_ADDRESS][23:16];
    assign dio_or_adr   = regsfile[REG_MOPADRS_ADDRESS][15: 8];
    assign dio_xor_adr  = regsfile[REG_MOPADRS_ADDRESS][ 7: 0];
    
    assign pwms[31] = pwm_31;
    assign pwms[30] = pwm_30;
    assign pwms[29] = pwm_29;
    assign pwms[28] = pwm_28;
    assign pwms[27] = pwm_27;
    assign pwms[26] = pwm_26;
    assign pwms[25] = pwm_25;
    assign pwms[24] = pwm_24;
    assign pwms[23] = pwm_23;
    assign pwms[22] = pwm_22;
    assign pwms[21] = pwm_21;
    assign pwms[20] = pwm_20;
    assign pwms[19] = pwm_19;
    assign pwms[18] = pwm_18;
    assign pwms[17] = pwm_17;
    assign pwms[16] = pwm_16;
    assign pwms[15] = pwm_15;
    assign pwms[14] = pwm_14;
    assign pwms[13] = pwm_13;
    assign pwms[12] = pwm_12;
    assign pwms[11] = pwm_11;
    assign pwms[10] = pwm_10;
    assign pwms[ 9] = pwm_09;
    assign pwms[ 8] = pwm_08;
    assign pwms[ 7] = pwm_07;
    assign pwms[ 6] = pwm_06;
    assign pwms[ 5] = pwm_05;
    assign pwms[ 4] = pwm_04;
    assign pwms[ 3] = pwm_03;
    assign pwms[ 2] = pwm_02;
    assign pwms[ 1] = pwm_01;
    assign pwms[ 0] = pwm_00;

    wire [15:0]   dbg_highs;
    wire [15:0]   dbg_lows;
    wire [15:0]   pwm00H;
    wire [15:0]   pwm00L;
    wire [15:0]   epsH;
    wire [15:0]   epsL;
    
    assign pwm00H    = pwm_00[31:16];
    assign pwm00L    = pwm_00[15: 0];
    
    assign dbg_highs = regsfile[14][31:16];
    assign dbg_lows  = regsfile[14][15: 0];
    
    assign epsH      = regsfile[15][31:16];
    assign epsL      = regsfile[15][15: 0];

    assign dbg_00    = ((pwm00H > dbg_highs-epsH) && (pwm00H < dbg_highs+epsH)) && ((pwm00L > dbg_lows-epsL) && (pwm00L < dbg_lows+epsL)); 
endmodule
