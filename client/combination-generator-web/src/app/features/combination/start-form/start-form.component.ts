import { Component, output } from '@angular/core';
import { FormControl, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';

@Component({
  selector: 'app-start-form',
  imports: [ReactiveFormsModule],
  templateUrl: './start-form.component.html',
  styleUrl: './start-form.component.scss',
})
export class StartFormComponent {
  readonly start = output<number>();

  readonly form = new FormGroup({
    n: new FormControl<number | null>(null, {
      validators: [Validators.required, Validators.min(1), Validators.max(20)],
    }),
  });

  onSubmit(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    const n = this.form.controls.n.value;
    if (n !== null) {
      this.start.emit(n);
    }
  }
}
