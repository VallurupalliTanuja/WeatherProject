import { DatePipe, DecimalPipe } from '@angular/common';
import { Component, computed, inject, signal } from '@angular/core';
import { STATUS_LABELS, WEATHER_COLUMNS } from '../constants/weather.constants';
import { WeatherColumn } from '../models/weather-column';
import { WeatherResult } from '../models/weather-result';
import { WeatherStatus } from '../models/weather-status';
import { WeatherService } from '../services/weather-service';

@Component({
  selector: 'app-weather-table',
  imports: [DatePipe, DecimalPipe],
  templateUrl: './weather-table.html',
  styleUrl: './weather-table.css',
})
export class WeatherTable {
  protected readonly columns = WEATHER_COLUMNS;
  protected readonly statusLabels = STATUS_LABELS;
  protected readonly successStatus = WeatherStatus.Success;

  protected readonly sortKey = signal<WeatherColumn['key']>('date');
  protected readonly ascending = signal(true);

  protected readonly weather = inject(WeatherService).getWeather();

  protected readonly rows = computed(() => {
    if (!this.weather.hasValue()) {
      return [];
    }

    return this.sortRows(this.weather.value().results, this.sortKey(), this.ascending());
  });

  protected sortBy(key: WeatherColumn['key']): void {
    if (this.sortKey() === key) {
      this.ascending.set(!this.ascending());
      return;
    }

    this.sortKey.set(key);
    this.ascending.set(true);
  }

  protected ariaSort(key: WeatherColumn['key']): 'ascending' | 'descending' | null {
    if (this.sortKey() !== key) {
      return null;
    }

    return this.ascending() ? 'ascending' : 'descending';
  }

  protected retry(): void {
    this.weather.reload();
  }

  private sortRows(
    rows: WeatherResult[],
    key: WeatherColumn['key'],
    ascending: boolean,
  ): WeatherResult[] {
    return [...rows].sort((a, b) => {
      const first = a[key];
      const second = b[key];

      if (first === second) {
        return 0;
      }

      // Failed dates have no values, so keep them last in both directions.
      if (first === null) {
        return 1;
      }

      if (second === null) {
        return -1;
      }

      return first < second === ascending ? -1 : 1;
    });
  }
}
