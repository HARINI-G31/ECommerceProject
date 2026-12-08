import { StatusLabelPipe } from './status-label.pipe';

describe('StatusLabelPipe', () => {
  const pipe = new StatusLabelPipe();

  it('labels true as Active', () => {
    expect(pipe.transform(true)).toBe('Active');
  });

  it('labels false as Inactive', () => {
    expect(pipe.transform(false)).toBe('Inactive');
  });
});
