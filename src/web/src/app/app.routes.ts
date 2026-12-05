import { Routes } from '@angular/router';
import { Playlist } from './pages/playlist';
import { RegionDetail } from './pages/region-detail';
import { RegionList } from './pages/region-list';
import { Search } from './pages/search';

export const routes: Routes = [
  { path: '', component: RegionList, title: 'World Music Survey' },
  { path: 'regions/:stem', component: RegionDetail, title: 'Region · World Music Survey' },
  { path: 'search', component: Search, title: 'Search · World Music Survey' },
  { path: 'playlist', component: Playlist, title: 'Playlists · World Music Survey' },
  { path: 'playlist/:stem', component: Playlist, title: 'Playlists · World Music Survey' },
  { path: '**', redirectTo: '' },
];
