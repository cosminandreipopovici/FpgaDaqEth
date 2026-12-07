`timescale 1ns / 1ps

module Ddr3Manager(
        
        input              clk_100,
        input              reset,
        
        input              ui_clk,
        input              ui_clk_sync_rst,
        
        input              wr_cdc_128_dst_vld,
        input      [127:0] wr_cdc_128_dst_dat,
        
        input              wr_cdc_8_dst_vld,
        input      [  7:0] wr_cdc_8_dst_dat,
        
        output reg         rd_cdc_128_src_snd,
        output reg [127:0] rd_cdc_128_src_dat,
        input              rd_cdc_128_src_fre,    
               
        input              init_calib_complete,
        
        output reg [ 27:0] app_addr,
        output reg [  2:0] app_cmd,
        output reg         app_en,
        input              app_rdy,
        
        output reg [127:0] app_wdf_data,
        output reg         app_wdf_end,
        output             app_wdf_mask,
        output reg         app_wdf_wren,
        input              app_wdf_rdy,
        
        input      [127:0] app_rd_data,
        input              app_rd_data_end,
        input              app_rd_data_valid,
        
        output             app_sr_req,
        output             app_ref_req,
        output             app_zq_req,

        output reg         mem_full,
        output reg         mem_read_complete,
        
        output reg [ 27:0] wr_addr_out,
        output reg [ 27:0] rd_addr_out,
        
        //input              Daq_Suspend,
        
        output             dbg_val_rd_8_commit,
        output             dbg_app_rd_data_valid,
        
        output             dbg_ddr3_wr,
        output             dbg_ddr3_rd,
        output             dbg_ready_safe
    );
    
    localparam ADDR_OFFSET= 28'd8;

    localparam CMD_WRITE  = 3'b000;
    localparam CMD_READ   = 3'b001;

    localparam ST_NOT_CAL = 4'd0;
    localparam ST_CAL_DON = 4'd1;
    
    localparam ST_ME_WS_0 = 4'd2;
    localparam ST_ME_WR_0 = 4'd3;
    localparam ST_ME_WC_0 = 4'd4;
    
    localparam ST_ME_RS_0 = 4'd5;
    localparam ST_ME_RC_0 = 4'd6;
    localparam ST_ME_RW_0 = 4'd7;

    localparam ADDR_MAX   = 28'd134_217_720;

    localparam R_CMD_CLMM = 8'h90;
    localparam R_CMD_READ = 8'h91;

    reg [  3:0] state;
    reg [ 27:0] wr_addr;
    //reg         wr_word_regd;
    
    reg [ 27:0] rd_addr;
    //reg         reading;
    
    //REGs for receiving 128 b DAQ data from WR_CDC_128
    reg [127:0] wr_cdc_128_dst_reg;   
    
    //REGs for reading data
    reg [  1:0] state_wr_8;
    reg         read_done;
    reg         read_done_ack;
    
    //Regs and wires for transfering addresses from ui_clk domain to clk_100 domain
    reg [  9:0] tcnt;
    wire vld;
    wire [27:0] wr_addr_100;
    wire [27:0] rd_addr_100;
    reg         mem_full_reg;
    reg         mem_read_complete_reg;
    wire        mem_full_100;
    wire        mem_read_complete_100;
    
    //Regs for assuring operations only when ready is "safe"
    reg [6:0] rcnt;
    reg       ready_hold;
    wire      ready_safe;
    localparam RCNT_MIN = 7'd5;
    localparam RCNT_MAX = 7'd70;
    
    //DDR3 MIG Control FSM
    always @(posedge ui_clk) begin
        if(ui_clk_sync_rst == 1'b1) begin
            state        <= ST_NOT_CAL;
            wr_addr      <= 28'd0;
            rd_addr      <= 28'd0;
            
            app_addr     <= 28'd0;
            app_cmd      <= CMD_WRITE;
            app_en       <= 1'd0; 

            app_wdf_data <= 128'd0;
            app_wdf_end  <=   1'd0;
            app_wdf_wren <=   1'd0;

            mem_full_reg <=   1'd0;
            
            read_done_ack<=   1'd0;
            
            wr_cdc_128_dst_reg <= 128'd0;
        end

        else if(state==ST_NOT_CAL && init_calib_complete == 1'b0) begin
            state        <=  ST_NOT_CAL;
        end
        else if(state==ST_NOT_CAL && init_calib_complete == 1'b1) begin
            state        <=  ST_CAL_DON;
        end
    
        else if(/*state==ST_CAL_DON && */wr_cdc_8_dst_vld==1'b1 && wr_cdc_8_dst_dat == R_CMD_CLMM) begin
            state        <= ST_NOT_CAL;
            wr_addr      <= 28'd0;
            rd_addr      <= 28'd0;
            
            app_addr     <= 28'd0;
            app_cmd      <= CMD_WRITE;
            app_en       <= 1'd0; 

            app_wdf_data <= 128'd0;
            app_wdf_end  <=   1'd0;
            app_wdf_wren <=   1'd0;

            mem_full_reg <=   1'd0;
            
            read_done_ack<=   1'd0;
            
            wr_cdc_128_dst_reg <= 128'd0;
        end
        
        else if(state==ST_CAL_DON && wr_cdc_8_dst_vld==1'b1 && wr_cdc_8_dst_dat==R_CMD_READ && rd_addr <= wr_addr-28'd8) begin
            read_done_ack<=   1'b0;
            state        <= ST_ME_RS_0;
        end
        else if(state==ST_CAL_DON && wr_cdc_8_dst_vld==1'b1 && wr_cdc_8_dst_dat==R_CMD_READ && rd_addr > wr_addr-28'd8) begin
            read_done_ack<=   1'b0;
            state        <= ST_CAL_DON;
        end

        else if(state==ST_CAL_DON && wr_cdc_128_dst_vld == 1'b1 && wr_addr <= ADDR_MAX) begin
            state              <= ST_ME_WS_0;
            wr_cdc_128_dst_reg <= wr_cdc_128_dst_dat;
        end
        else if(state==ST_CAL_DON && wr_cdc_128_dst_vld == 1'b1 && wr_addr >  ADDR_MAX) begin
            mem_full_reg  <= 1'b1;
            state         <= ST_CAL_DON;
        end

        //WR DAQ Data to DDR3
        
        else if(state == ST_ME_WS_0 && ready_safe == 1'b0) begin
            state         <= ST_ME_WS_0;
        end
        
        else if(state == ST_ME_WS_0 && ready_safe == 1'b1) begin
            state         <= ST_ME_WR_0;
        end
        
        else if(state==ST_ME_WR_0) begin
            app_en             <=   1'b1;
            app_wdf_wren       <=   1'b1;
            app_wdf_end        <=   1'd1;
            app_cmd            <= CMD_WRITE;
            app_addr           <= wr_addr;
            app_wdf_data       <= wr_cdc_128_dst_reg;
            state              <= ((app_rdy==1'b1 && app_wdf_rdy==1'b1))?(ST_ME_WC_0):(ST_ME_WR_0);
        end

        else if(state==ST_ME_WC_0) begin
            app_en             <=   1'b0;
            app_wdf_wren       <=   1'b0;
            app_wdf_end        <=   1'd0;
            app_wdf_data       <= 128'd0;
            wr_addr            <= wr_addr + 28'd8;
            wr_cdc_128_dst_reg <= 128'd0;
            state              <= ST_CAL_DON;
        end
        //

        //RD DAQ Data from DDR3
        
        else if(state==ST_ME_RS_0 && ready_safe == 1'b0) begin
            state        <= ST_ME_RS_0;
        end
        else if(state==ST_ME_RS_0 && ready_safe == 1'b1) begin
            app_en       <=   1'b1;
            app_cmd      <= CMD_READ;
            app_addr     <= rd_addr;
            state        <= ST_ME_RC_0;
        end
        else if(state==ST_ME_RC_0) begin    
            app_en       <=   1'b0;
            app_cmd      <= CMD_WRITE;
            rd_addr      <= rd_addr + 28'd8;
            state        <= ST_ME_RW_0;
        end
        
        else if(state==ST_ME_RW_0 && read_done == 1'b1) begin
            read_done_ack<= 1'b1;
            state        <= ST_CAL_DON;
        end
        else if(state==ST_ME_RW_0 && read_done == 1'b0) begin
            state        <= ST_ME_RW_0;
        end

    end
    
    //FSM for reading data
    always @(posedge ui_clk) begin
        if(ui_clk_sync_rst==1'b1) begin
            rd_cdc_128_src_snd  <=   1'd0;
            rd_cdc_128_src_dat  <= 128'd0;
            read_done           <=   1'd0;
            state_wr_8          <=   2'd0;
        end

        else if(state_wr_8==2'd0 && app_rd_data_valid == 1'b0) begin
            state_wr_8          <=   2'd0;
        end
        else if(state_wr_8==2'd0 && app_rd_data_valid == 1'b1) begin
            rd_cdc_128_src_snd  <=   1'b1;
            rd_cdc_128_src_dat  <= app_rd_data;
            read_done           <=   1'b1;
            state_wr_8          <=   2'd2;
        end
        
        else if(state_wr_8==2'd2) begin
            rd_cdc_128_src_snd  <=   1'd0;
            rd_cdc_128_src_dat  <= 128'd0;
            state_wr_8          <=   2'd3;
        end
        
        else if(state_wr_8 == 2'd3 && read_done_ack==1'b1) begin           
            read_done           <=   1'd0;
            state_wr_8          <=   2'd0;
        end
    end
    //**********************************

    
    assign app_sr_req        =  1'b0;
    assign app_ref_req       =  1'b0;
    assign app_zq_req        =  1'b0;   
    assign app_wdf_mask      = 16'd0;  
    
    
    //FSM for transfering address clock from ui_clk domain to clk_100 domain
    //****************************************
    always @(posedge ui_clk) begin
        if(ui_clk_sync_rst == 1'b1) begin
            tcnt <= 10'd0;
        end
        else if(tcnt <= 10'd1022) begin
            tcnt <= tcnt + 10'd1;
        end
        else if(tcnt == 10'd1023) begin
            tcnt <= 10'd0;
        end
    end
    
    CDC#(.WIDTH(58)) CDC_WR_ADDRESSES
    (
        .src_clk(ui_clk),
        .src_res(ui_clk_sync_rst),
        .src_snd(tcnt==10'd1023),
        .src_dat({mem_full_reg, mem_read_complete_reg, wr_addr, rd_addr}),
        .src_fre(),
        
        .dst_clk(clk_100),
        .dst_res(reset),
        .dst_vld(vld),
        .dst_dat({mem_full_100, mem_read_complete_100, wr_addr_100, rd_addr_100})
    );
    
    always @(posedge clk_100) begin
        if(reset == 1'b1) begin
            wr_addr_out       <= 28'd0;
            rd_addr_out       <= 28'd0;
            mem_full          <=  1'd0;
            mem_read_complete <=  1'd0;
        end
        else if(vld == 1'b1) begin
            wr_addr_out       <= wr_addr_100;
            rd_addr_out       <= rd_addr_100;
            mem_full          <= mem_full_100;
            mem_read_complete <= mem_read_complete_100;           
        end
    end    
    //****************************************
    
    //FSM for ready counter
    always @(posedge ui_clk) begin
        if(ui_clk_sync_rst == 1'b1) begin
            rcnt       <= 7'd0;
            ready_hold <= 1'd0;
        end
        else if(ready_hold == 1'b0 && app_rdy == 1'b1) begin
            rcnt       <= 7'd0;
            ready_hold <= app_rdy;
        end
        else if(ready_hold == 1'b1 && app_rdy == 1'b1) begin
            rcnt       <= rcnt + 7'd1;
            ready_hold <= app_rdy;
        end
        else if(ready_hold == 1'b1 && app_rdy == 1'b0) begin
            ready_hold <= app_rdy;
        end
        else if(ready_hold == 1'b0 && app_rdy == 1'b0) begin
            ready_hold <= app_rdy;
        end
    end
    
    //FSM for mem_read_complete
    always @(posedge ui_clk) begin
        if(ui_clk_sync_rst == 1'b1) begin
            mem_read_complete_reg <= 1'b0;
        end
        else if(wr_addr == rd_addr && wr_addr != 28'd0) begin
            mem_read_complete_reg <= 1'b1;
        end
        else if(wr_addr == rd_addr && wr_addr == 28'd0) begin
            mem_read_complete_reg <= 1'b0;
        end
    end
    
    //Debug Signal Assignments
    assign ready_safe = ((rcnt >= RCNT_MIN) && (rcnt <= RCNT_MAX));
    assign dbg_ready_safe = ready_safe;
    assign dbg_val_rd_8_commit = 1'd0;  
    assign dbg_app_rd_data_valid = (state_wr_8==1'd0 && app_rd_data_valid == 1'b1);   
    assign dbg_ddr3_wr = (state == ST_ME_WR_0);
    assign dbg_ddr3_rd = (state == ST_ME_RC_0); 
endmodule
