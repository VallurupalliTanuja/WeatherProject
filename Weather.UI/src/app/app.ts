import { Component, signal } from '@angular/core';
import { WeatherTable } from './weather/weather-table';

@Component({
  imports: [WeatherTable],
  selector: 'app-root',
  styleUrl: './app.css',
  templateUrl: './app.html',
})
export class App {
  protected readonly title = signal('Dallas Weather');
}
