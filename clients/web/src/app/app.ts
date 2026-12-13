import { Component } from '@angular/core';
import { RouterOutlet } from '@angular/router';
import { NgxSonnerToaster } from 'ngx-sonner';
import { Footer } from '@components/layout/footer/footer';
import { NavBar } from '@components/layout/nav-bar/nav-bar';

@Component({
  selector: 'wn-root',
  imports: [ RouterOutlet, NgxSonnerToaster, NavBar, Footer],
  templateUrl: './app.html',
  styleUrl: './app.css',
})
export class App {}
