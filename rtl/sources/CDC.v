`timescale 1ns / 1ps

module CDC
    #(parameter WIDTH=8)
    (
        input                  src_clk,
        input                  src_res,
        input                  src_snd,
        input      [WIDTH-1:0] src_dat,
        output                 src_fre,
        
        input                  dst_clk,
        input                  dst_res,
        output reg             dst_vld,
        output reg [WIDTH-1:0] dst_dat
    );

    reg        state;
    reg        statee;
    
    reg [WIDTH-1:0]  src_in;
    reg              src_send;
    wire             src_rcv;
       
    wire             dest_req;
    wire [WIDTH-1:0] dest_out;
    reg              dest_ack;
    
    xpm_cdc_handshake 
    #(
        .WIDTH         (WIDTH),
        .INIT_SYNC_FF  (1),
        .SRC_SYNC_FF   (2),
        .DEST_SYNC_FF  (2),
        .DEST_EXT_HSK  (0),       
        .SIM_ASSERT_CHK(1)
    )
    XPM_CDC_HANDSHAKE_inst_100_200
    (
        .src_clk(src_clk),
        .src_in(src_in),
        .src_send(src_send),
        .src_rcv(src_rcv),
        
        .dest_clk(dst_clk),
        .dest_req(dest_req),
        .dest_out(dest_out),
        .dest_ack(dest_ack)
    );
    
    always @(posedge src_clk) begin
        if(src_res == 1'b1) begin
            src_send <= 1'd0;
            src_in   <= {WIDTH{1'b0}};
            state    <= 1'd0;
        end
        
        else if(state == 1'd0 && src_snd == 1'b1) begin
            src_send <= 1'b1;
            src_in   <= src_dat;
            state    <= 1'd1;
        end
        else if(state == 1'd0 && src_snd == 1'b0) begin
            state    <= 1'd0;
        end
        
        else if(state == 1'd1 && src_rcv == 1'b1) begin
            src_send <= 1'd0;
            src_in   <= {WIDTH{1'b0}};
            state    <= 1'd0;
        end
        else if(state == 1'd1 && src_rcv == 1'b0) begin
            state    <= 1'd1;
        end
    end
    
    always @(posedge dst_clk) begin
        if(dst_res == 1'b1) begin
            dst_vld      <= 1'd0;
            dst_dat      <= {WIDTH{1'b0}};
            dest_ack     <= 1'd0;
            statee       <= 1'd0; 
        end
        
        else if(statee == 1'd0 && dest_req == 1'b1) begin
            dst_vld      <= 1'b1;
            dst_dat      <= dest_out;
            dest_ack     <= 1'b1;
            statee       <= 1'd1;
        end
        else if(statee == 1'd0 && dest_req == 1'b0) begin
            statee       <= 1'd0;
        end
        
        else if(statee == 1'd1) begin
            dst_vld      <= 1'd0;
            dst_dat      <= {WIDTH{1'b0}};
            dest_ack     <= 1'd0;
            statee       <= 1'd0;   
        end
    end

    assign src_fre = (src_rcv == 1'b0); 

endmodule

