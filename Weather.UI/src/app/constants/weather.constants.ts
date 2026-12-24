import { WeatherColumn } from '../models/weather-column';
import { WeatherStatus } from '../models/weather-status';

export const WEATHER_API_URL = '/api/weather';

export const WEATHER_COLUMNS: WeatherColumn[] = [
  { key: 'date', label: 'Date' },
  { key: 'minTemperature', label: 'Min temp (°C)' },
  { key: 'maxTemperature', label: 'Max temp (°C)' },
  { key: 'precipitation', label: 'Precipitation (mm)' },
];

export const STATUS_LABELS: Record<WeatherStatus, string> = {
  [WeatherStatus.Success]: 'Loaded',
  [WeatherStatus.NoData]: 'No data for this date',
  [WeatherStatus.ApiError]: 'Open-Meteo returned an error',
  [WeatherStatus.NetworkError]: 'Open-Meteo could not be reached',
};
