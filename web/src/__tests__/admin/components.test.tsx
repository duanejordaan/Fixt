import { describe, it, expect } from 'vitest';
import { render, screen } from '@testing-library/react';
import { StatCard } from '@/components/admin/stat-card';
import { StatusBadge } from '@/components/admin/status-badge';
import { AdminPageHeader } from '@/components/admin/admin-page-header';
import { Users } from 'lucide-react';

describe('StatCard', () => {
  it('renders title and value', () => {
    render(<StatCard title="Total Users" value={150} icon={Users} />);

    expect(screen.getByText('Total Users')).toBeInTheDocument();
    expect(screen.getByText('150')).toBeInTheDocument();
  });

  it('renders description when provided', () => {
    render(
      <StatCard title="Revenue" value="R50,000" description="Last 30 days" icon={Users} />
    );

    expect(screen.getByText('Last 30 days')).toBeInTheDocument();
  });
});

describe('StatusBadge', () => {
  it('renders status text with spaces before capitals', () => {
    render(<StatusBadge status="UnderReview" />);

    expect(screen.getByText('Under Review')).toBeInTheDocument();
  });

  it('renders simple status as-is', () => {
    render(<StatusBadge status="Open" />);

    expect(screen.getByText('Open')).toBeInTheDocument();
  });

  it('renders Verified with green styling', () => {
    const { container } = render(<StatusBadge status="Verified" />);
    const badge = container.firstChild as HTMLElement;
    expect(badge.className).toContain('bg-green-100');
  });

  it('renders Rejected with red styling', () => {
    const { container } = render(<StatusBadge status="Rejected" />);
    const badge = container.firstChild as HTMLElement;
    expect(badge.className).toContain('bg-red-100');
  });

  it('renders Pending with yellow styling', () => {
    const { container } = render(<StatusBadge status="Pending" />);
    const badge = container.firstChild as HTMLElement;
    expect(badge.className).toContain('bg-yellow-100');
  });

  it('renders unknown status with gray fallback', () => {
    const { container } = render(<StatusBadge status="UnknownStatus" />);
    const badge = container.firstChild as HTMLElement;
    expect(badge.className).toContain('bg-gray-100');
  });
});

describe('AdminPageHeader', () => {
  it('renders title and description', () => {
    render(
      <AdminPageHeader
        title="User Management"
        description="View and manage all platform users"
      />
    );

    expect(screen.getByText('User Management')).toBeInTheDocument();
    expect(screen.getByText('View and manage all platform users')).toBeInTheDocument();
  });

  it('renders actions when provided', () => {
    render(
      <AdminPageHeader
        title="Dashboard"
        actions={<button>Export</button>}
      />
    );

    expect(screen.getByText('Export')).toBeInTheDocument();
  });

  it('does not render description when not provided', () => {
    render(<AdminPageHeader title="Simple Title" />);

    expect(screen.getByText('Simple Title')).toBeInTheDocument();
    // Only the title should be rendered
    const container = screen.getByText('Simple Title').parentElement;
    expect(container?.children.length).toBe(1);
  });
});
