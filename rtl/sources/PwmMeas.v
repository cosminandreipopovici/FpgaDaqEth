`timescale 1ns / 1ps

module PwmMeas(
    input         clk_100,
    input         reset,

    input  [31:0] dio_inputs,
    
    output [31:0] pwm_31,
    output [31:0] pwm_30,
    output [31:0] pwm_29,
    output [31:0] pwm_28,
    output [31:0] pwm_27,
    output [31:0] pwm_26,
    output [31:0] pwm_25,
    output [31:0] pwm_24,
    output [31:0] pwm_23,
    output [31:0] pwm_22,
    output [31:0] pwm_21,
    output [31:0] pwm_20,
    output [31:0] pwm_19,
    output [31:0] pwm_18,
    output [31:0] pwm_17,
    output [31:0] pwm_16,
    output [31:0] pwm_15,
    output [31:0] pwm_14,
    output [31:0] pwm_13,
    output [31:0] pwm_12,
    output [31:0] pwm_11,
    output [31:0] pwm_10,
    output [31:0] pwm_09,
    output [31:0] pwm_08,
    output [31:0] pwm_07,
    output [31:0] pwm_06,
    output [31:0] pwm_05,
    output [31:0] pwm_04,
    output [31:0] pwm_03,
    output [31:0] pwm_02,
    output [31:0] pwm_01,
    output [31:0] pwm_00
    
    
    
);

    wire [15:0] highs [0:31];
    wire [15:0] lows  [0:31];

    wire pwmMeasTrigger;

    genvar i;

    PwmSampleRateGenerator PwmSampleRateGenerator_inst(
        .clk_100(clk_100),
		.reset(reset),
        .samplePeriod(8'd99), 
        .pwmMeasTrigger(pwmMeasTrigger)
    );

    generate
        for(i=0;i<32;i=i+1) begin
            PwmMeasOne PwmMeasOne_inst(
		      .clk_100(clk_100),
		      .reset(reset),

		      .channel(dio_inputs[i]),

		      .pwmMeasTrigger(pwmMeasTrigger),

		      .high(highs[i]),
		      .low(lows[i])
	        );
        end 
    endgenerate

    assign pwm_31={highs[31], lows[31]};
    assign pwm_30={highs[30], lows[30]};
    assign pwm_29={highs[29], lows[29]};
    assign pwm_28={highs[28], lows[28]};
    assign pwm_27={highs[27], lows[27]};
    assign pwm_26={highs[26], lows[26]};
    assign pwm_25={highs[25], lows[25]};
    assign pwm_24={highs[24], lows[24]};
    assign pwm_23={highs[23], lows[23]};
    assign pwm_22={highs[22], lows[22]};
    assign pwm_21={highs[21], lows[21]};
    assign pwm_20={highs[20], lows[20]};
    assign pwm_19={highs[19], lows[19]};
    assign pwm_18={highs[18], lows[18]};
    assign pwm_17={highs[17], lows[17]};
    assign pwm_16={highs[16], lows[16]};
    assign pwm_15={highs[15], lows[15]};
    assign pwm_14={highs[14], lows[14]};
    assign pwm_13={highs[13], lows[13]};
    assign pwm_12={highs[12], lows[12]};
    assign pwm_11={highs[11], lows[11]};
    assign pwm_10={highs[10], lows[10]};
    assign pwm_09={highs[ 9], lows[ 9]};
    assign pwm_08={highs[ 8], lows[ 8]};
    assign pwm_07={highs[ 7], lows[ 7]};
    assign pwm_06={highs[ 6], lows[ 6]};
    assign pwm_05={highs[ 5], lows[ 5]};
    assign pwm_04={highs[ 4], lows[ 4]};
    assign pwm_03={highs[ 3], lows[ 3]};
    assign pwm_02={highs[ 2], lows[ 2]};
    assign pwm_01={highs[ 1], lows[ 1]};
    assign pwm_00={highs[ 0], lows[ 0]};


    

endmodule
