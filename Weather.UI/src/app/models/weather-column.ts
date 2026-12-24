import { WeatherResult } from './weather-result';

export interface WeatherColumn {
  key: Exclude<keyof WeatherResult, 'status'>;
  label: string;
}
