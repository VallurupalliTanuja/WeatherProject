import { WeatherResult } from './weather-result';

export interface WeatherResponse {
  results: WeatherResult[];
  invalidDates: string[];
}
