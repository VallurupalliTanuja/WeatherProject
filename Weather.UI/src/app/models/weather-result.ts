import { WeatherStatus } from './weather-status';

export interface WeatherResult {
  date: string;
  minTemperature: number | null;
  maxTemperature: number | null;
  precipitation: number | null;
  status: WeatherStatus;
}
