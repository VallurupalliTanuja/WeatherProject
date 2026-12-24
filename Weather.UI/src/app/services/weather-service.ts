import { httpResource, HttpResourceRef } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { WEATHER_API_URL } from '../constants/weather.constants';
import { WeatherResponse } from '../models/weather-response';

@Injectable({ providedIn: 'root' })
export class WeatherService {
  getWeather(): HttpResourceRef<WeatherResponse | undefined> {
    return httpResource<WeatherResponse>(() => {
      return WEATHER_API_URL;
    });
  }
}
