`timescale 1ns / 1ps

module CommandTranslator(
    input               clk,
    input               reset,
    input       [  7:0] UDP_RxData,
    input               UDP_RxValid,
    input               UDP_RxLast,
    output reg          UDP_RxReady,
    output reg          CMD_Commit,
    output reg [   7:0] CMD_Type,
    output reg [  71:0] CMD_Data
    //,output reg          udp_rx_led
    );
    
    localparam CS_POS = 4'd10;
    
    integer i;
    
    reg [7:0]           PacketByteCnt;
    reg [7:0]           Packet [0:10];
    reg                 PacketReceived;
    reg                 PacketClearAll;
    //reg [7:0]           PacketChecksum;
    
    always @(posedge clk)
    begin
        if(reset==1'b1) begin
            UDP_RxReady    <=    1'b1;
            PacketByteCnt  <=    8'd0;
            for(i=0;i<11;i=i+1) begin Packet[i]=8'd0; end
            PacketReceived <=    1'd0;
            PacketClearAll <=    1'd0;
            CMD_Commit     <=    1'd0;
            CMD_Type       <=    8'd0;
            //CMD_Length     <=    8'd0;
            //CMD_Address    <=    8'd0;
            CMD_Data       <=   72'd0;
            //udp_rx_led     <=    1'd0;
        end
        else if(PacketClearAll==1'b1) begin
            UDP_RxReady    <=    1'b1;
            PacketByteCnt  <=    8'd0;
            for(i=0;i<11;i=i+1) begin Packet[i]=8'd0; end
            PacketReceived <=    1'd0;
            PacketClearAll <=    1'd0;
            CMD_Commit     <=    1'd0;
            CMD_Type       <=    8'd0;
            //CMD_Length     <=    8'd0;
            //CMD_Address    <=    8'd0;
            CMD_Data       <=   72'd0;
            //udp_rx_led     <=    1'd0;
        end
        else if(PacketReceived==1'b0) begin
            if(UDP_RxValid==1) begin
                if(UDP_RxLast==1'b0) begin
                    Packet[PacketByteCnt]<=UDP_RxData;
                    PacketByteCnt<=PacketByteCnt+1;
                end
                else begin
                    Packet[PacketByteCnt]<=UDP_RxData;
                    PacketByteCnt<=PacketByteCnt+1;
                    PacketReceived<=1'b1;
                end
                //udp_rx_led  <= 1'b1;
            end
        end
        else if(PacketReceived==1'b1) begin
            UDP_RxReady<=1'b0;
            PacketReceived<=1'b0;
                CMD_Commit  <= 1'b1;
                CMD_Type    <= Packet[0];
                for(i=0;i<9;i=i+1) begin
                    CMD_Data[(8*i) +: 8] <= Packet[i+1];
                end
            PacketClearAll<=1'b1;
        end
    end
    
endmodule
