use esp_idf_hal::prelude::*;
use esp_idf_hal::uart::*;
use esp_idf_hal::delay::FreeRtos;
use core::time::Duration;

fn main() -> ! {
    esp_idf_svc::sys::esp!(esp_idf_svc::sys::esp_log_level_set("*", esp_idf_svc::sys::esp_log_level_t_ESP_LOG_INFO)).unwrap();
    
    let peripherals = esp_idf_hal::peripherals::Peripherals::take().unwrap();
    let tx_pin = peripherals.pins.gpio1; // UART0 TX
    let rx_pin = peripherals.pins.gpio3; // UART0 RX
    
    let uart = peripherals.uart0;
    
    let mut config = UartConfig::default();
    config.set_baudrate(Baudrate::Baud115200);
    
    // Driver takes ownership of the UART and pins
    let mut driver = UartDriver::new(
        uart,
        tx_pin,
        rx_pin,
        Option::<esp_idf_hal::gpio::Gpio0>::None,
        Option::<esp_idf_hal::gpio::Gpio0>::None,
        &config,
    )
    .expect("Failed to create UART driver");
    
    println!("Verdant Key device initialized. UART0 at 115200 baud.");
    
    let mut buf = [0u8; 256];
    
    loop {
        // Read up to 256 bytes, blocking up to 100ms
        match driver.read(&mut buf, Duration::from_millis(100)) {
            Ok(len) if len > 0 => {
                // Echo the received bytes back
                let _ = driver.write(&buf[..len]);
            }
            Ok(_) => {
                // No data available within timeout; continue loop
            }
            Err(_) => {
                // Read error; ignore and continue
            }
        }
        
        FreeRtos::delay_ms(10);
    }
}
