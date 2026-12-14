import { Component, input, signal } from '@angular/core';
import { MediaTile } from '@components/media-tile/media-tile';
import { TmdbMediaPreviewDto } from '@models';

const MOCK_MOVIES: readonly TmdbMediaPreviewDto[] = [
  { id: 27205, title: 'Incepcja', poster_path: '/oYuLEt3zVCKq57qu2F8dT7NIa6f.jpg', media_type: 'movie', release_date: '2010-07-15', popularity: 98.5 },
  { id: 157336, title: 'Interstellar', poster_path: '/gEU2QniE6E77NI6lCU6MxlNBvIx.jpg', media_type: 'movie', release_date: '2014-11-05', popularity: 96.2 },
  { id: 155, title: 'Mroczny Rycerz', poster_path: '/qJ2tW6WMUDux911r6m7haRef0WH.jpg', media_type: 'movie', release_date: '2008-07-16', popularity: 95.1 },
  { id: 603, title: 'Matrix', poster_path: '/f89U3ADr1oiB1s9GkdPOEpXUk5H.jpg', media_type: 'movie', release_date: '1999-03-31', popularity: 92.4 },
  { id: 438631, title: 'Diuna', poster_path: '/d5NXSklXo0qyIYkgV94XAgMIckC.jpg', media_type: 'movie', release_date: '2021-09-15', popularity: 91.8 },
  { id: 693134, title: 'Diuna: Część druga', poster_path: '/1pdfLvkbY9ohJlCjQH2CZjjYVvJ.jpg', media_type: 'movie', release_date: '2024-02-27', popularity: 94.0 },
  { id: 335984, title: 'Blade Runner 2049', poster_path: '/gajva2L0rPYkEWjzgFlBXCAVBE5.jpg', media_type: 'movie', release_date: '2017-10-04', popularity: 88.3 },
  { id: 550, title: 'Podziemny krąg', poster_path: '/pB8BM7pdSp6B6Ih7QZ4DrQ3PmJK.jpg', media_type: 'movie', release_date: '1999-10-15', popularity: 89.7 },
  { id: 680, title: 'Pulp Fiction', poster_path: '/d5iIlFn5s0ImszYzBPb8JPIfbXD.jpg', media_type: 'movie', release_date: '1994-09-10', popularity: 87.9 },
  { id: 278, title: 'Skazani na Shawshank', poster_path: '/9cqNxx0GxF0bflZmeSMuL5tnGzr.jpg', media_type: 'movie', release_date: '1994-09-23', popularity: 93.1 },
  { id: 238, title: 'Ojciec chrzestny', poster_path: '/3bhkrj58Vtu7enYsRolD1fZdja1.jpg', media_type: 'movie', release_date: '1972-03-14', popularity: 90.2 },
  { id: 872585, title: 'Oppenheimer', poster_path: '/8Gxv8gSFCU0XGDykEGv7zR1n2ua.jpg', media_type: 'movie', release_date: '2023-07-19', popularity: 91.0 },
  { id: 569094, title: 'Spider-Man: Poprzez multiwersum', poster_path: '/8Vt6mWEReuy4Of61Lnj5Xj704m8.jpg', media_type: 'movie', release_date: '2023-05-31', popularity: 89.4 },
  { id: 329865, title: 'Nowy początek', poster_path: '/x2FJsf1ElAgr63Y3PNPtJrcmpoe.jpg', media_type: 'movie', release_date: '2016-11-10', popularity: 82.6 },
  { id: 11324, title: 'Wyspa tajemnic', poster_path: '/4GDy0PHYX3VRXUtwK5ysFbg3kEx.jpg', media_type: 'movie', release_date: '2010-02-14', popularity: 85.0 },
  { id: 98, title: 'Gladiator', poster_path: '/ty8TGRuvJLPUmAR1H1nRIsgwvim.jpg', media_type: 'movie', release_date: '2000-05-04', popularity: 86.7 },
  { id: 244786, title: 'Whiplash', poster_path: '/7fn624j5lj3xTme2SgiLCeuedmO.jpg', media_type: 'movie', release_date: '2014-10-10', popularity: 81.9 },
  { id: 496243, title: 'Parasite', poster_path: '/7IiTTgloJzvGI1TAYymCfbfl3vT.jpg', media_type: 'movie', release_date: '2019-05-30', popularity: 84.5 },
  { id: 1124, title: 'Prestiż', poster_path: '/tRNlZbgNCNOpLpbPEz5L8G8A0JN.jpg', media_type: 'movie', release_date: '2006-10-17', popularity: 83.2 },
  { id: 807, title: 'Siedem', poster_path: '/6yoghtyTpznpBik8EngEmJskVUO.jpg', media_type: 'movie', release_date: '1995-09-22', popularity: 84.1 },
  { id: 76341, title: 'Mad Max: Na drodze gniewu', poster_path: '/8tZYtuWezp8JbcsvHYO0O46tFbo.jpg', media_type: 'movie', release_date: '2015-05-13', popularity: 82.0 },
  { id: 245891, title: 'John Wick', poster_path: '/fZPSd91yGE9fCcCe6OoQr6E3Bev.jpg', media_type: 'movie', release_date: '2014-10-22', popularity: 85.8 },
  { id: 120, title: 'Władca Pierścieni: Drużyna Pierścienia', poster_path: '/6oom5QYQ2yQTMJIbnvbkBL9cHo6.jpg', media_type: 'movie', release_date: '2001-12-18', popularity: 91.5 },
  { id: 122, title: 'Władca Pierścieni: Powrót króla', poster_path: '/rCzpDGLbOoPwLjy3OAm5NUPOTrC.jpg', media_type: 'movie', release_date: '2003-12-01', popularity: 92.0 },
  { id: 348, title: 'Obcy — 8. pasażer Nostromo', poster_path: '/vfrQk5IPloGg1v9Rzbh2Eg3VGyM.jpg', media_type: 'movie', release_date: '1979-05-25', popularity: 80.4 },
  { id: 280, title: 'Terminator 2: Dzień sądu', poster_path: '/5M0j0B18abtBI5gi2RhfjjurTqb.jpg', media_type: 'movie', release_date: '1991-07-03', popularity: 81.3 },
  { id: 68718, title: 'Django', poster_path: '/7oWY8VDWW7thTzWh3OKYRkWUlD5.jpg', media_type: 'movie', release_date: '2012-12-25', popularity: 84.9 },
  { id: 475557, title: 'Joker', poster_path: '/udDclJoHjfjb8Ekgsd4FDteOkCU.jpg', media_type: 'movie', release_date: '2019-10-01', popularity: 87.2 },
  { id: 545611, title: 'Wszystko wszędzie naraz', poster_path: '/w3LxiVYdWWRvEVdn5RYq6jIqkb1.jpg', media_type: 'movie', release_date: '2022-03-24', popularity: 83.7 },
  { id: 37165, title: 'Truman Show', poster_path: '/vuza0WqY239yBXOadKlGwJsZJFE.jpg', media_type: 'movie', release_date: '1998-06-04', popularity: 82.8 },
];

@Component({
  selector: 'wn-homepage',
  imports: [MediaTile],
  templateUrl: './homepage.html',
  styleUrl: './homepage.css',
})
export class Homepage {
  readonly mediaType = input<'movie' | 'tv'>('movie');

  readonly movies = signal<readonly TmdbMediaPreviewDto[]>(MOCK_MOVIES);
  
}
