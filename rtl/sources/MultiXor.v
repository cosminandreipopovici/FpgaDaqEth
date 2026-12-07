`timescale 1ns / 1ps

module MultiXor(
    input  [31:0] dio_inputs,
    input  [31:0] dio_xor_mask,
    output        dio_xor
);

    assign dio_xor = 
        (dio_xor_mask[31] == 1'b1 ? dio_inputs[31] : 1'b0) ^ 
        (dio_xor_mask[30] == 1'b1 ? dio_inputs[30] : 1'b0) ^ 
        (dio_xor_mask[29] == 1'b1 ? dio_inputs[29] : 1'b0) ^ 
        (dio_xor_mask[28] == 1'b1 ? dio_inputs[28] : 1'b0) ^ 
        (dio_xor_mask[27] == 1'b1 ? dio_inputs[27] : 1'b0) ^ 
        (dio_xor_mask[26] == 1'b1 ? dio_inputs[26] : 1'b0) ^ 
        (dio_xor_mask[25] == 1'b1 ? dio_inputs[25] : 1'b0) ^ 
        (dio_xor_mask[24] == 1'b1 ? dio_inputs[24] : 1'b0) ^ 
        (dio_xor_mask[23] == 1'b1 ? dio_inputs[23] : 1'b0) ^ 
        (dio_xor_mask[22] == 1'b1 ? dio_inputs[22] : 1'b0) ^ 
        (dio_xor_mask[21] == 1'b1 ? dio_inputs[21] : 1'b0) ^ 
        (dio_xor_mask[20] == 1'b1 ? dio_inputs[20] : 1'b0) ^ 
        (dio_xor_mask[19] == 1'b1 ? dio_inputs[19] : 1'b0) ^ 
        (dio_xor_mask[18] == 1'b1 ? dio_inputs[18] : 1'b0) ^ 
        (dio_xor_mask[17] == 1'b1 ? dio_inputs[17] : 1'b0) ^ 
        (dio_xor_mask[16] == 1'b1 ? dio_inputs[16] : 1'b0) ^ 
        (dio_xor_mask[15] == 1'b1 ? dio_inputs[15] : 1'b0) ^ 
        (dio_xor_mask[14] == 1'b1 ? dio_inputs[14] : 1'b0) ^ 
        (dio_xor_mask[13] == 1'b1 ? dio_inputs[13] : 1'b0) ^ 
        (dio_xor_mask[12] == 1'b1 ? dio_inputs[12] : 1'b0) ^ 
        (dio_xor_mask[11] == 1'b1 ? dio_inputs[11] : 1'b0) ^ 
        (dio_xor_mask[10] == 1'b1 ? dio_inputs[10] : 1'b0) ^ 
        (dio_xor_mask[ 9] == 1'b1 ? dio_inputs[ 9] : 1'b0) ^ 
        (dio_xor_mask[ 8] == 1'b1 ? dio_inputs[ 8] : 1'b0) ^ 
        (dio_xor_mask[ 7] == 1'b1 ? dio_inputs[ 7] : 1'b0) ^ 
        (dio_xor_mask[ 6] == 1'b1 ? dio_inputs[ 6] : 1'b0) ^ 
        (dio_xor_mask[ 5] == 1'b1 ? dio_inputs[ 5] : 1'b0) ^ 
        (dio_xor_mask[ 4] == 1'b1 ? dio_inputs[ 4] : 1'b0) ^ 
        (dio_xor_mask[ 3] == 1'b1 ? dio_inputs[ 3] : 1'b0) ^ 
        (dio_xor_mask[ 2] == 1'b1 ? dio_inputs[ 2] : 1'b0) ^ 
        (dio_xor_mask[ 1] == 1'b1 ? dio_inputs[ 1] : 1'b0) ^ 
        (dio_xor_mask[ 0] == 1'b1 ? dio_inputs[ 0] : 1'b0) ;

        
endmodule