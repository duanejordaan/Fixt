'use client';

import { useState, useCallback } from 'react';
import { Star } from 'lucide-react';
import { cn } from '@/lib/utils';

interface StarRatingProps {
  /** Current rating value (1-5, or 0 for unset). Supports decimals for readonly display. */
  value: number;
  /** Callback when a star is clicked (omit for readonly). */
  onChange?: (value: number) => void;
  /** Whether the rating is read-only (no interaction). */
  readonly?: boolean;
  /** Size of each star in pixels. Defaults to 20. */
  size?: number;
  /** Maximum number of stars. Defaults to 5. */
  maxStars?: number;
  /** Optional label for accessibility. */
  label?: string;
  /** Additional className for the container. */
  className?: string;
}

export function StarRating({
  value,
  onChange,
  readonly = false,
  size = 20,
  maxStars = 5,
  label = 'Rating',
  className,
}: StarRatingProps) {
  const [hoverValue, setHoverValue] = useState(0);

  const handleClick = useCallback(
    (starIndex: number) => {
      if (!readonly && onChange) {
        onChange(starIndex);
      }
    },
    [readonly, onChange]
  );

  const handleKeyDown = useCallback(
    (e: React.KeyboardEvent, starIndex: number) => {
      if (readonly || !onChange) return;
      if (e.key === 'Enter' || e.key === ' ') {
        e.preventDefault();
        onChange(starIndex);
      }
    },
    [readonly, onChange]
  );

  const isInteractive = !readonly && !!onChange;
  const displayValue = isInteractive && hoverValue > 0 ? hoverValue : value;

  return (
    <div
      className={cn('inline-flex items-center gap-0.5', className)}
      role="group"
      aria-label={label}
    >
      {Array.from({ length: maxStars }, (_, i) => {
        const starIndex = i + 1;
        const fillPercent = getFillPercent(displayValue, starIndex);

        return (
          <button
            key={starIndex}
            type="button"
            disabled={readonly}
            tabIndex={isInteractive ? 0 : -1}
            className={cn(
              'relative shrink-0 p-0 border-0 bg-transparent',
              isInteractive && 'cursor-pointer hover:scale-110 transition-transform focus:outline-none focus-visible:ring-2 focus-visible:ring-ring focus-visible:ring-offset-1 rounded-sm',
              readonly && 'cursor-default'
            )}
            style={{ width: size, height: size }}
            onClick={() => handleClick(starIndex)}
            onMouseEnter={() => isInteractive && setHoverValue(starIndex)}
            onMouseLeave={() => isInteractive && setHoverValue(0)}
            onKeyDown={(e) => handleKeyDown(e, starIndex)}
            aria-label={`${starIndex} star${starIndex !== 1 ? 's' : ''}`}
            aria-pressed={isInteractive ? starIndex <= value : undefined}
          >
            {/* Background star (empty) */}
            <Star
              className="absolute inset-0 text-gray-300"
              style={{ width: size, height: size }}
              strokeWidth={1.5}
            />
            {/* Foreground star (filled) with clip for partial fill */}
            {fillPercent > 0 && (
              <div
                className="absolute inset-0 overflow-hidden"
                style={{ width: `${fillPercent}%` }}
              >
                <Star
                  className="text-yellow-400 fill-yellow-400"
                  style={{ width: size, height: size }}
                  strokeWidth={1.5}
                />
              </div>
            )}
          </button>
        );
      })}
    </div>
  );
}

/** Calculate fill percentage for a star based on the current value. */
function getFillPercent(value: number, starIndex: number): number {
  if (value >= starIndex) return 100;
  if (value <= starIndex - 1) return 0;
  // Partial fill for decimal values (readonly display)
  return Math.round((value - (starIndex - 1)) * 100);
}
