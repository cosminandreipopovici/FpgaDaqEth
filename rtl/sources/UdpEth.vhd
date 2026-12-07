
library IEEE;
use IEEE.STD_LOGIC_1164.ALL;

entity UdpEth is
    Port ( Clk : in STD_LOGIC;
           Reset : in STD_LOGIC;
           IP_Addr : in STD_LOGIC_VECTOR (31 downto 0);
           
           MII_REF_CLK_25M : out STD_LOGIC;
           MII_RST_N : out STD_LOGIC;
           MII_COL : in STD_LOGIC;
           MII_CRS : in STD_LOGIC;
           MII_RX_CLK : in STD_LOGIC;
           MII_CRS_DV : in STD_LOGIC;
           MII_RXD : in STD_LOGIC_VECTOR (3 downto 0);
           MII_RXERR : in STD_LOGIC;
           MII_TX_CLK : in STD_LOGIC;
           MII_TXEN : out STD_LOGIC;
           MII_TXD : out STD_LOGIC_VECTOR (3 downto 0);
           MII_MDC : out STD_LOGIC;
           MII_MDIO : inout STD_LOGIC;
           
           UDP0_Reset : in STD_LOGIC;
           UDP0_Service : in STD_LOGIC_VECTOR (15 downto 0);
           UDP0_ServerPort : in STD_LOGIC_VECTOR (15 downto 0);
           UDP0_Connected : out STD_LOGIC;
           UDP0_OutIsEmpty : out STD_LOGIC;
           
           UDP0_TxData : in STD_LOGIC_VECTOR (7 downto 0);
           UDP0_TxValid : in STD_LOGIC;
           UDP0_TxReady : out STD_LOGIC;
           UDP0_TxLast : in STD_LOGIC;
           
           UDP0_RxData : out STD_LOGIC_VECTOR (7 downto 0);
           UDP0_RxValid : out STD_LOGIC;
           UDP0_RxReady : in STD_LOGIC;
           UDP0_RxLast : out STD_LOGIC
           
           --;SPI_CSn         : out std_logic; 
            --SPI_SCK         : out std_logic; 
            --SPI_MOSI        : out std_logic; 
            --SPI_MISO        : in  std_logic
           
           ;qspi_cs         : out std_logic;
           qspi_dq         : inout std_logic_vector(1 downto 0)   -- dg(0) is MOSI, dq(1) MISO        
            --qspi_dq         : inout std_logic_vector(3 downto 0)   -- dg(0) is MOSI, dq(1) MISO
           
           
           );
end UdpEth;

architecture Behavioral of UdpEth is



component FC1003_MII is
    port (
        --Sys/Common
        Clk             : in  std_logic; --100 MHz
        Reset           : in  std_logic; --Active high
        UseDHCP         : in  std_logic; --'1' to use DHCP
        IP_Addr         : in  std_logic_vector(31 downto 0); --IP address if not using DHCP
        IP_Ok           : out std_logic; --DHCP ready

        --MAC/MII
        MII_REF_CLK_25M : out std_logic; --MII continous 25 MHz reference clock
        MII_RST_N       : out std_logic; --Phy reset, active low
        MII_COL         : in  std_logic; --Collision detect
        MII_CRS         : in  std_logic; --Carrier sense
        MII_RX_CLK      : in  std_logic; --Receive clock
        MII_CRS_DV      : in  std_logic; --Receive data valid
        MII_RXD         : in  std_logic_vector(3 downto 0); --Receive data
        MII_RXERR       : in  std_logic; --Receive error
        MII_TX_CLK      : in  std_logic; --Transmit clock
        MII_TXEN        : out std_logic; --Transmit enable
        MII_TXD         : out std_logic_vector(3 downto 0); --Transmit data
        MII_MDC         : out std_logic; --Management clock
        MII_MDIO        : inout std_logic; --Management data

        --SPI/Boot Control
        SPI_CSn         : out std_logic; --Chip select
        SPI_SCK         : out std_logic; --Serial clock
        SPI_MOSI        : out std_logic; --Master out slave in
        SPI_MISO        : in  std_logic; --Master in slave out

        --Logic Analyzer
        LA0_TrigIn      : in  std_logic; --Trigger input
        LA0_Clk         : in  std_logic; --Clock
        LA0_TrigOut     : out std_logic; --Trigger out
        LA0_Signals     : in  std_logic_vector(31 downto 0); --Signals
        LA0_SampleEn    : in  std_logic; --Sample enable

        --UDP Basic Server
        UDP0_Reset      : in  std_logic; --Reset interface, active high
        UDP0_Service    : in  std_logic_vector(15 downto 0); --Service
        UDP0_ServerPort : in  std_logic_vector(15 downto 0); --UDP local server port
        UDP0_Connected  : out std_logic; --Client connected
        UDP0_OutIsEmpty : out std_logic; --All outgoing data acked
        UDP0_TxData     : in  std_logic_vector(7 downto 0); --Transmit data
        UDP0_TxValid    : in  std_logic; --Transmit data valid
        UDP0_TxReady    : out std_logic; --Transmit data ready
        UDP0_TxLast     : in  std_logic; --Transmit data last
        UDP0_RxData     : out std_logic_vector(7 downto 0); --Receive data
        UDP0_RxValid    : out std_logic; --Receive data valid
        UDP0_RxReady    : in  std_logic; --Receive data ready
        UDP0_RxLast     : out std_logic  --Transmit data last
    );
end component;


begin

i_FC1003_MII : FC1003_MII
    port map(
        Clk     => Clk,
        Reset   => Reset,
        UseDHCP => '0',
        --IP_Addr => x"A9FEF0F0"
        IP_Addr => IP_Addr,
        IP_Ok   => open,
        
        MII_REF_CLK_25M => MII_REF_CLK_25M,
        MII_RST_N       => MII_RST_N,
        --MII_RST_N       => mii_eth_reset_n,
        MII_COL         => MII_COL,
        MII_CRS         => MII_CRS,
        MII_RX_CLK      => MII_RX_CLK,
        MII_CRS_DV      => MII_CRS_DV,
        MII_RXD         => MII_RXD,
        MII_RXERR       => MII_RXERR,
        MII_TX_CLK      => MII_TX_CLK,
        MII_TXEN        => MII_TXEN,
        MII_TXD         => MII_TXD,
        MII_MDC         => MII_MDC,
        MII_MDIO        => MII_MDIO,
        
        UDP0_Reset      => UDP0_Reset,
        UDP0_Service    => UDP0_Service,
        UDP0_ServerPort => UDP0_ServerPort,
        UDP0_Connected  => UDP0_Connected,
        UDP0_OutIsEmpty => UDP0_OutIsEmpty,
        UDP0_TxData     => UDP0_TxData,
        UDP0_TxValid    => UDP0_TxValid,
        UDP0_TxReady    => UDP0_TxReady,
        UDP0_TxLast     => UDP0_TxLast,
        UDP0_RxData     => UDP0_RxData,
        UDP0_RxValid    => UDP0_RxValid,
        UDP0_RxReady    => UDP0_RxReady,
        UDP0_RxLast     => UDP0_RxLast,
        
        LA0_TrigIn      => '0',
        LA0_Clk         => Clk,
        LA0_TrigOut     => open,
        LA0_Signals     => x"00000000",
        LA0_SampleEn    => '0',
        
        SPI_CSn         => qspi_cs,
        SPI_SCK         => open,
        SPI_MOSI        => qspi_dq(0),
        SPI_MISO        => qspi_dq(1)
    );

end Behavioral;
