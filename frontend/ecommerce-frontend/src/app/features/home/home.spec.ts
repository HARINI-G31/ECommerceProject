import { ComponentFixture, TestBed } from '@angular/core/testing';
import { Home } from './home';

describe('Home', () => {
  let component: Home;
  let fixture: ComponentFixture<Home>;

  afterEach(() => {
    vi.restoreAllMocks();
  });

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [Home],
    }).compileComponents();

    fixture = TestBed.createComponent(Home);
    component = fixture.componentInstance;

    fixture.detectChanges();
  });

  it('should create the Home component', () => {
    expect(component).toBeTruthy();
  });

  it('should display an initialization message', () => {
    expect(fixture.nativeElement.textContent).toContain('Home component initialized.');
  });

  it('should display the home page content', () => {
    const compiled = fixture.nativeElement as HTMLElement;

    expect(compiled.querySelector('h1')?.textContent).toContain('Home Works!');
    expect(compiled.textContent).toContain('Welcome to my E-Commerce project.');
    expect(compiled.textContent).toContain(component.title);
    expect(compiled.querySelector('button')?.disabled).toBe(false);
    expect(compiled.querySelector('input')).not.toBeNull();
  });

  it('should display a message when the button is clicked', () => {
    const button = (fixture.nativeElement as HTMLElement).querySelectorAll('button')[1];

    button.click();
    fixture.detectChanges();

    expect(fixture.nativeElement.textContent).toContain('Button clicked!');
  });

  it('should display the entered name immediately', async () => {
    const input = (fixture.nativeElement as HTMLElement).querySelector('input')!;

    input.value = 'Sam';
    input.dispatchEvent(new Event('input'));
    fixture.detectChanges();
    await fixture.whenStable();

    expect(fixture.nativeElement.textContent).toContain('Hello, Sam!');
  });

  it('should log a message when the Home component is destroyed', () => {
    const logSpy = vi.spyOn(console, 'log').mockImplementation(() => {});

    fixture.destroy();

    expect(logSpy).toHaveBeenCalledWith('Home component destroyed.');
  });
});