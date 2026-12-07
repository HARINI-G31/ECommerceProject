import { Component, OnDestroy, OnInit } from '@angular/core';
import { FormsModule } from '@angular/forms';

@Component({
  imports: [FormsModule],
  selector: 'app-home',
  styleUrl: './home.css',
  templateUrl: './home.html',
})
export class Home implements OnInit, OnDestroy {
  title = 'Welcome to my Angular learning page!';
  buttonDisabled = false;
  userName = '';
  message = '';
  initializationMessage = '';

  ngOnInit(): void {
    this.initializationMessage = 'Home component initialized.';
  }

  ngOnDestroy(): void {
    console.log('Home component destroyed.');
  }

  showMessage(): void {
    this.message = 'Button clicked!';
  }
}
