`timescale 1ns / 1ps

module Memory(
        input          clk_100,
        input          clk_200,
        
        input          reset,
        
        input          Daq_Data_Comm,
        input  [ 63:0] Daq_Data_Value,     
        
        inout  [ 15:0] ddr3_dq,
        inout  [  1:0] ddr3_dqs_n,
        inout  [  1:0] ddr3_dqs_p,
        output [ 13:0] ddr3_addr,
        output [  2:0] ddr3_ba,
        output         ddr3_ras_n,
        output         ddr3_cas_n,
        output         ddr3_we_n,
        output         ddr3_reset_n,
        output [  0:0] ddr3_ck_p,
        output [  0:0] ddr3_ck_n,
        output [  0:0] ddr3_cke,
        output [  0:0] ddr3_cs_n,
        output [  1:0] ddr3_dm,
        output [  0:0] ddr3_odt,
        
        output         mem_full,
        output         mem_read_complete,
             
        output [ 27:0] wr_addr_out,
        output [ 27:0] rd_addr_out,
        
        //input          Daq_Suspend,
        
        input          wr_cdc_8_src_snd,
        input  [  7:0] wr_cdc_8_src_dat,
        output         wr_cdc_8_src_fre,
               
        output         rd_cdc_128_dst_vld,
        output [127:0] rd_cdc_128_dst_dat,
        
        output         dbg_daq_8b_commit,
        output         dbg_data_128b_commit,
        
        output         dbg_val_rd_8_commit,
        output         dbg_app_rd_data_valid,
        
        input          clr_mem_str,
        
        output         dbg_raw_app_rdy,
        output         dbg_raw_app_rd_data_valid,
        output         dbg_raw_app_en,
        output         dbg_raw_app_wdf_rdy,
        
        output         dbg_ddr3_wr,
        output         dbg_ddr3_rd,
        output         dbg_ready_safe,
        
        output         dbg_ui_clk
    );
    
    wire         daq_8b_commit;
    wire [  7:0] daq_8b_value;

    wire         data_128b_commit;
    wire [127:0] data_128b_value;
    
    //*******************************
    
    wire         wr_cdc_128_src_snd;
    wire [127:0] wr_cdc_128_src_dat;
    wire         wr_cdc_128_src_fre;
 
    wire         wr_cdc_128_dst_vld;
    wire [127:0] wr_cdc_128_dst_dat;
    
    //*******************************
     
    wire         wr_cdc_8_dst_vld;
    wire [  7:0] wr_cdc_8_dst_dat;
    
    //*******************************
       
    wire         rd_cdc_128_src_snd;
    wire [127:0] rd_cdc_128_src_dat;
    wire         rd_cdc_128_src_fre;
    
    //*******************************
    
    wire         ui_clk;
    wire         ui_clk_sync_rst;
    
    wire         init_calib_complete;
        
    wire [ 11:0] device_temp;     
        
    wire [ 27:0] app_addr;
    wire [  2:0] app_cmd;
    wire         app_en;
    wire         app_rdy;
        
    wire [127:0] app_wdf_data;
    wire         app_wdf_end;
    wire         app_wdf_mask;
    wire         app_wdf_wren;
    wire         app_wdf_rdy;
        
    wire [127:0] app_rd_data;
    wire         app_rd_data_end;
    wire         app_rd_data_valid;
        
    wire         app_sr_req;
    wire         app_ref_req;
    wire         app_zq_req;
        
    wire         app_sr_active;
    wire         app_ref_ack;
    wire         app_zq_ack;

    DaqDataTo8b DaqDataTo8b_inst(
        .clk_100(clk_100),
        .reset(reset),
        .Daq_Data_Comm(Daq_Data_Comm),
        .Daq_Data_Value(Daq_Data_Value),
        .daq_8b_commit(daq_8b_commit),
        .daq_8b_value(daq_8b_value),
        .clr_mem_str(clr_mem_str)
    );

    Data8b2Data128bEnqueuer Data8b2Data128bEnqueuer_inst(
        .clk_100(clk_100),
        .reset(reset),
        
        .daq_8b_commit(daq_8b_commit),
        .daq_8b_value(daq_8b_value),
        
        .data_128b_commit(data_128b_commit),
        .data_128b_value(data_128b_value),
        
        .clr_mem_str(clr_mem_str)
    );
    
    Data128bEnqueur Data128bEnqueur_inst(
        .clk_100(clk_100),
        .reset(reset),
        
        .data_128b_commit(data_128b_commit),
        .data_128b_value(data_128b_value),
        
        .wr_cdc_128_src_snd(wr_cdc_128_src_snd),
        .wr_cdc_128_src_dat(wr_cdc_128_src_dat)
    );
        
    CDC#(.WIDTH(128)) WR_CDC_128(
        .src_clk(clk_100),
        .src_res(reset),
        .src_snd(wr_cdc_128_src_snd),
        .src_dat(wr_cdc_128_src_dat),
        .src_fre(wr_cdc_128_src_fre),
        
        .dst_clk(ui_clk),
        .dst_res(ui_clk_sync_rst),
        .dst_vld(wr_cdc_128_dst_vld),
        .dst_dat(wr_cdc_128_dst_dat)
    );
    
    CDC#(.WIDTH(8)) WR_CDC_8(
        .src_clk(clk_100),
        .src_res(reset),
        .src_snd(wr_cdc_8_src_snd),
        .src_dat(wr_cdc_8_src_dat),
        .src_fre(wr_cdc_8_src_fre),
        
        .dst_clk(ui_clk),
        .dst_res(ui_clk_sync_rst),
        .dst_vld(wr_cdc_8_dst_vld),
        .dst_dat(wr_cdc_8_dst_dat)
    );
    
    CDC#(.WIDTH(128)) RD_CDC_128(
        .src_clk(ui_clk),
        .src_res(ui_clk_sync_rst),
        
        .src_snd(rd_cdc_128_src_snd),
        .src_dat(rd_cdc_128_src_dat),
        .src_fre(rd_cdc_128_src_fre),
        
        .dst_clk(clk_100),
        .dst_res(reset),
        .dst_vld(rd_cdc_128_dst_vld),
        .dst_dat(rd_cdc_128_dst_dat)
    );
    
        
    Ddr3Manager Ddr3Manager_inst(
        .clk_100(clk_100),
        .reset(reset),
    
        .ui_clk(ui_clk),
        .ui_clk_sync_rst(ui_clk_sync_rst),
        
        .wr_cdc_128_dst_vld(wr_cdc_128_dst_vld),
        .wr_cdc_128_dst_dat(wr_cdc_128_dst_dat),
        
        .wr_cdc_8_dst_vld(wr_cdc_8_dst_vld),
        .wr_cdc_8_dst_dat(wr_cdc_8_dst_dat),
        
        .rd_cdc_128_src_snd(rd_cdc_128_src_snd),
        .rd_cdc_128_src_dat(rd_cdc_128_src_dat),
        .rd_cdc_128_src_fre(rd_cdc_128_src_fre),
        
        .init_calib_complete(init_calib_complete),
        
        .app_addr(app_addr),
        .app_cmd(app_cmd),
        .app_en(app_en),
        .app_rdy(app_rdy),
        
        .app_wdf_data(app_wdf_data),
        .app_wdf_end(app_wdf_end),
        .app_wdf_mask(app_wdf_mask),
        .app_wdf_wren(app_wdf_wren),
        .app_wdf_rdy(app_wdf_rdy),
        
        .app_rd_data(app_rd_data),
        .app_rd_data_end(app_rd_data_end),
        .app_rd_data_valid(app_rd_data_valid),
        
        .app_sr_req(app_sr_req),
        .app_ref_req(app_ref_req),
        .app_zq_req(app_zq_req),

        .mem_full(mem_full),
        .mem_read_complete(mem_read_complete),
        
        .wr_addr_out(wr_addr_out),
        .rd_addr_out(rd_addr_out),
        
        //.Daq_Suspend(Daq_Suspend),
        
        .dbg_val_rd_8_commit(dbg_val_rd_8_commit),
        .dbg_app_rd_data_valid(dbg_app_rd_data_valid),
        
        .dbg_ddr3_wr(dbg_ddr3_wr),
        .dbg_ddr3_rd(dbg_ddr3_rd),
        .dbg_ready_safe(dbg_ready_safe)
    );
    
    mig_7series_0 MIG_inst(
        .ddr3_dq(ddr3_dq),
        .ddr3_dqs_n(ddr3_dqs_n),
        .ddr3_dqs_p(ddr3_dqs_p),
        .ddr3_addr(ddr3_addr),
        .ddr3_ba(ddr3_ba),
        .ddr3_ras_n(ddr3_ras_n),
        .ddr3_cas_n(ddr3_cas_n),
        .ddr3_we_n(ddr3_we_n),
        .ddr3_reset_n(ddr3_reset_n),
        .ddr3_ck_p(ddr3_ck_p),
        .ddr3_ck_n(ddr3_ck_n),
        .ddr3_cke(ddr3_cke),
        .ddr3_cs_n(ddr3_cs_n),
        .ddr3_dm(ddr3_dm),
        .ddr3_odt(ddr3_odt),
        
        .sys_clk_i(clk_100),
        .clk_ref_i(clk_200),
        
        .sys_rst(reset),
        
        .app_addr(app_addr),
        .app_cmd(app_cmd),
        .app_en(app_en),
        .app_wdf_data(app_wdf_data),
        .app_wdf_end(app_wdf_end),
        .app_wdf_mask(app_wdf_mask),
        .app_wdf_wren(app_wdf_wren),
        .app_rd_data(app_rd_data),
        .app_rd_data_end(app_rd_data_end),
        .app_rd_data_valid(app_rd_data_valid),
        .app_rdy(app_rdy),
        .app_wdf_rdy(app_wdf_rdy),
        .app_sr_req(app_sr_req),
        .app_ref_req(app_ref_req),
        .app_zq_req(app_zq_req),
        .app_sr_active(app_sr_active),
        .app_ref_ack(app_ref_ack),
        .app_zq_ack(app_zq_ack),
        .ui_clk(ui_clk),
        .ui_clk_sync_rst(ui_clk_sync_rst),  
        .init_calib_complete(init_calib_complete),       
        .device_temp(device_temp)
    );
    
    assign dbg_daq_8b_commit         = daq_8b_commit;
    assign dbg_data_128b_commit      = data_128b_commit;
        
    assign dbg_raw_app_rdy           = app_rdy;
    assign dbg_raw_app_rd_data_valid = app_rd_data_valid;
    assign dbg_raw_app_en            = app_en;
    assign dbg_raw_app_wdf_rdy       = app_wdf_rdy;
    
    assign dbg_ui_clk                = ui_clk;
endmodule
