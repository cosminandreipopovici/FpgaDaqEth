`timescale 1ns / 1ps

module MultiBitOperations(
    input  [31:0] dio_inputs,
    
    input  [31:0] dio_and_mask,
    input  [31:0] dio_or_mask,
    input  [31:0] dio_xor_mask,
    
    output        dio_and,
    output        dio_or,
    output        dio_xor
);

    MultiAnd MultiAnd_inst(
        .dio_inputs(dio_inputs),
        .dio_and_mask(dio_and_mask),
        .dio_and(dio_and)
    );

    MultiOr MultiOr_inst(
        .dio_inputs(dio_inputs),
        .dio_or_mask(dio_or_mask),
        .dio_or(dio_or)
    );

    MultiXor MultiXor_inst(
        .dio_inputs(dio_inputs),
        .dio_xor_mask(dio_xor_mask),
        .dio_xor(dio_xor)
    );
        
        
endmodule