`timescale 1ns / 1ps

module InputsNegator(
    input  [31:0] dio_inputs,
    input  [31:0] dio_neg_mask,
    output [31:0] dio_inputs_result
);

    assign dio_inputs_result = 
    {
        (dio_neg_mask[31] == 1'b0 ? dio_inputs[31] : !dio_inputs[31]),
        (dio_neg_mask[30] == 1'b0 ? dio_inputs[30] : !dio_inputs[30]),
        (dio_neg_mask[29] == 1'b0 ? dio_inputs[29] : !dio_inputs[29]),
        (dio_neg_mask[28] == 1'b0 ? dio_inputs[28] : !dio_inputs[28]),
        (dio_neg_mask[27] == 1'b0 ? dio_inputs[27] : !dio_inputs[27]),
        (dio_neg_mask[26] == 1'b0 ? dio_inputs[26] : !dio_inputs[26]),
        (dio_neg_mask[25] == 1'b0 ? dio_inputs[25] : !dio_inputs[25]),
        (dio_neg_mask[24] == 1'b0 ? dio_inputs[24] : !dio_inputs[24]),
        (dio_neg_mask[23] == 1'b0 ? dio_inputs[23] : !dio_inputs[23]),
        (dio_neg_mask[22] == 1'b0 ? dio_inputs[22] : !dio_inputs[22]),
        (dio_neg_mask[21] == 1'b0 ? dio_inputs[21] : !dio_inputs[21]),
        (dio_neg_mask[20] == 1'b0 ? dio_inputs[20] : !dio_inputs[20]),
        (dio_neg_mask[19] == 1'b0 ? dio_inputs[19] : !dio_inputs[19]),
        (dio_neg_mask[18] == 1'b0 ? dio_inputs[18] : !dio_inputs[18]),
        (dio_neg_mask[17] == 1'b0 ? dio_inputs[17] : !dio_inputs[17]),
        (dio_neg_mask[16] == 1'b0 ? dio_inputs[16] : !dio_inputs[16]),
        (dio_neg_mask[15] == 1'b0 ? dio_inputs[15] : !dio_inputs[15]),
        (dio_neg_mask[14] == 1'b0 ? dio_inputs[14] : !dio_inputs[14]),
        (dio_neg_mask[13] == 1'b0 ? dio_inputs[13] : !dio_inputs[13]),
        (dio_neg_mask[12] == 1'b0 ? dio_inputs[12] : !dio_inputs[12]),
        (dio_neg_mask[11] == 1'b0 ? dio_inputs[11] : !dio_inputs[11]),
        (dio_neg_mask[10] == 1'b0 ? dio_inputs[10] : !dio_inputs[10]),
        (dio_neg_mask[ 9] == 1'b0 ? dio_inputs[ 9] : !dio_inputs[ 9]),
        (dio_neg_mask[ 8] == 1'b0 ? dio_inputs[ 8] : !dio_inputs[ 8]),
        (dio_neg_mask[ 7] == 1'b0 ? dio_inputs[ 7] : !dio_inputs[ 7]),
        (dio_neg_mask[ 6] == 1'b0 ? dio_inputs[ 6] : !dio_inputs[ 6]),
        (dio_neg_mask[ 5] == 1'b0 ? dio_inputs[ 5] : !dio_inputs[ 5]),
        (dio_neg_mask[ 4] == 1'b0 ? dio_inputs[ 4] : !dio_inputs[ 4]),
        (dio_neg_mask[ 3] == 1'b0 ? dio_inputs[ 3] : !dio_inputs[ 3]),
        (dio_neg_mask[ 2] == 1'b0 ? dio_inputs[ 2] : !dio_inputs[ 2]),
        (dio_neg_mask[ 1] == 1'b0 ? dio_inputs[ 1] : !dio_inputs[ 1]),
        (dio_neg_mask[ 0] == 1'b0 ? dio_inputs[ 0] : !dio_inputs[ 0])
    };
        
        
endmodule