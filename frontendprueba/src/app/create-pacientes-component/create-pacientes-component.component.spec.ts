import { ComponentFixture, TestBed } from '@angular/core/testing';

import { CreatePacientesComponentComponent } from './create-pacientes-component.component';

describe('CreatePacientesComponentComponent', () => {
  let component: CreatePacientesComponentComponent;
  let fixture: ComponentFixture<CreatePacientesComponentComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [CreatePacientesComponentComponent]
    })
    .compileComponents();
    
    fixture = TestBed.createComponent(CreatePacientesComponentComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
