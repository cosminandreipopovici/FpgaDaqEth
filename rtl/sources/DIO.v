`timescale 1ns / 1ps

module DIO(
		input         clk_100,
		input  		  reset,
		
		input  [31:0] dio_directions,
		input  [31:0] dio_outputs,
		
		output [31:0] dio_inputs,
		
		inout  [31:0] dio
    );

	genvar i;
	
	reg [31:0] dig_i;
	reg [31:0] dig_o;
	
	generate
		for(i=0;i<32;i=i+1) begin : mux_for_directions
			assign dio[i]     = (dio_directions[i]==1'b1)?(dig_o[i]):(1'bz);			 
		end
	endgenerate
	
	assign dio_inputs = dig_i;
	
	always @(posedge clk_100) begin
		
		if(reset == 1'b1) begin
			dig_i <= 32'd0;
			dig_o <= 32'd0;
		end
		else begin
			dig_o <= dio_outputs;
			dig_i <= dio;
		end
	
	end

endmodule
