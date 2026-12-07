`timescale 1ns / 1ps

module OutputsComposer(
    input      [31:0] dio_outputs,

    input      [ 7:0] dio_and_adr,
    input      [ 7:0] dio_or_adr,
    input      [ 7:0] dio_xor_adr,

    input             dio_and,
    input             dio_or,
    input             dio_xor,

    output reg [31:0] dio_outputs_result
);

    integer i;

    always @(dio_outputs, dio_and_adr, dio_or_adr, dio_xor_adr, dio_and, dio_or, dio_xor) begin
        for(i=0;i<32;i=i+1) begin
            dio_outputs_result[i] <= 
                ((i == dio_and_adr) ? (dio_and) : 
                ((i == dio_or_adr)  ? (dio_or)  : 
                ((i == dio_xor_adr) ? (dio_xor)   : dio_outputs[i])));
        end
    end
    
endmodule