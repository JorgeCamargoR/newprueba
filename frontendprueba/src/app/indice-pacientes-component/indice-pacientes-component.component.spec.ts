import { ComponentFixture, TestBed } from '@angular/core/testing';

import { IndicePacientesComponentComponent } from './indice-pacientes-component.component';

describe('IndicePacientesComponentComponent', () => {
  let component: IndicePacientesComponentComponent;
  let fixture: ComponentFixture<IndicePacientesComponentComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [IndicePacientesComponentComponent]
    })
    .compileComponents();
    
    fixture = TestBed.createComponent(IndicePacientesComponentComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
