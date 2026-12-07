`timescale 1ns / 1ps

module Daq(
    input              clk_100,
    input              reset,
    
    input              CMD_Commit,
    input      [  7:0] CMD_Type,  
    input      [  7:0] CMD_Data,
    
    output             DQ_REPLY_Commit,
    input              REP_Busy,
    
    input              DAQ_Enabled, 
    
    input              DAQ_ToPcRam_Enabled,
        
    input      [ 31:0] DAQ_US_TS, 

    output             Daq_Data_Comm,
    output     [ 63:0] Daq_Data_Value,
    
    output             Daq_Suspend,
    
    output             Daq_Data_Comm_ToPcRam,
    output   [ 63:0]   Daq_Data_Value_ToPcRam,
    
    inout      [ 31:0] dio,
    
    input      [ 31:0] dio_directions,
    input      [ 31:0] dio_outputs,
    input      [ 31:0] dio_inputs_filter,
    
    input      [ 31:0] dio_neg_mask,
    
    input      [ 31:0] dio_and_mask,
    input      [ 31:0] dio_or_mask,
    input      [ 31:0] dio_xor_mask,
    
    input      [  7:0] dio_and_adr,
    input      [  7:0] dio_or_adr,
    input      [  7:0] dio_xor_adr,
    
    output     [ 31:0] dio_inputs_outs,
    
    output     [ 31:0] Daq_Current_Value,
    
    output             dbg_dio_and/*,
    output             dbg_dio_or,
    output             dbg_dio_xor*/
);
    
    wire               DQ_Suspend;
    
    wire       [ 31:0] dio_inputs;            
    
    wire       [ 31:0] dio_inputs_result;
    wire       [ 31:0] dio_outputs_result;
    
    wire               dio_and;
    wire               dio_or;
    wire               dio_xor;
    
    DIO DIO_inst(
        .clk_100(clk_100),
        .reset(reset),
        
        .dio_directions(dio_directions),
        .dio_outputs(dio_outputs_result),
        
        .dio_inputs(dio_inputs),
        
        .dio(dio)
    );
    
    InputsNegator InputsNegator_inst(
        .dio_inputs(dio_inputs),
        .dio_neg_mask(dio_neg_mask),
        .dio_inputs_result(dio_inputs_result)
    );
    
    MultiBitOperations MultiBitOperations_inst(
        .dio_inputs(dio_inputs_result),
        
        .dio_and_mask(dio_and_mask),
        .dio_or_mask(dio_or_mask),
        .dio_xor_mask(dio_xor_mask),
        
        .dio_and(dio_and),
        .dio_or(dio_or),
        .dio_xor(dio_xor)    
    );
    
    OutputsComposer OutputsComposer_inst(
        .dio_outputs(dio_outputs),
        
        .dio_and_adr(dio_and_adr),
        .dio_or_adr(dio_or_adr),
        .dio_xor_adr(dio_xor_adr),
        
        .dio_and(dio_and),
        .dio_or(dio_or),
        .dio_xor(dio_xor),
        
        .dio_outputs_result(dio_outputs_result) 
    );
    
    DaqCentral DaqCentral_Inst
    (
        .clk(clk_100),
        .reset(reset),
        
        .CMD_Commit(CMD_Commit),
        .CMD_Type(CMD_Type),
        .CMD_Data(CMD_Data),
        
        .DQ_REPLY_Commit(DQ_REPLY_Commit),
        .DQ_Suspend(DQ_Suspend),
        
        .REP_Busy(REP_Busy)
    );
    
    WrFifoEnquer WrFifoEnquer_Inst
    (
        .clk_100(clk_100),
        .reset(reset),
        
        .DAQ_Enabled(DAQ_Enabled),
        .DAQ_ToPcRam_Enabled(DAQ_ToPcRam_Enabled),
        
        
        .dio_inputs(dio_inputs_result & dio_inputs_filter),

        .DAQ_US_TS(DAQ_US_TS),
        
        .Daq_Data_Comm(Daq_Data_Comm),
        .Daq_Data_Value(Daq_Data_Value),
        
        .Daq_Data_Comm_ToPcRam(Daq_Data_Comm_ToPcRam),
        .Daq_Data_Value_ToPcRam(Daq_Data_Value_ToPcRam),
        
        .DQ_Suspend(DQ_Suspend),
        
        .Daq_Current_Value(Daq_Current_Value)
    );
    
    assign Daq_Suspend = DQ_Suspend;
    assign dio_inputs_outs = dio_inputs_result;
    
    assign dbg_dio_and = dio_and;
    //assign dbg_dio_or  = dio_or;
    //assign dbg_dio_xor = dio_xor;
    
endmodule
