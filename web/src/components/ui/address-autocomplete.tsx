'use client';

import { useRef, useEffect, useState, useCallback } from 'react';
import { useLoadScript } from '@react-google-maps/api';
import { Input } from '@/components/ui/input';
import { cn } from '@/lib/utils';
import { MapPin, Loader2, AlertCircle } from 'lucide-react';

const LIBRARIES: ('places')[] = ['places'];

export interface AddressComponents {
  address: string;
  city: string;
  province: string;
  postalCode: string;
  latitude: number;
  longitude: number;
  googlePlaceId: string;
  formattedAddress: string;
}

interface AddressAutocompleteProps {
  value: string;
  onChange: (value: string) => void;
  onPlaceSelect: (components: AddressComponents) => void;
  placeholder?: string;
  disabled?: boolean;
  className?: string;
  error?: string;
}

/**
 * Parses Google place address_components into structured fields.
 * Handles SA address structure: street_number + route for address,
 * locality/sublocality for city, administrative_area_level_1 for province.
 */
function parseAddressComponents(
  place: google.maps.places.PlaceResult
): AddressComponents | null {
  if (!place.address_components || !place.geometry?.location) return null;

  const components = place.address_components;
  const get = (type: string): string =>
    components.find((c) => c.types.includes(type))?.long_name ?? '';
  const getShort = (type: string): string =>
    components.find((c) => c.types.includes(type))?.short_name ?? '';

  const streetNumber = get('street_number');
  const route = get('route');
  const subpremise = get('subpremise');

  // Build street address
  let address = '';
  if (subpremise) address += `Unit ${subpremise}, `;
  if (streetNumber && route) {
    address += `${streetNumber} ${route}`;
  } else if (route) {
    address += route;
  } else {
    // Fallback: use the first line of the formatted address
    address = place.formatted_address?.split(',')[0] ?? '';
  }

  // City: try locality, then sublocality, then postal_town
  const city =
    get('locality') ||
    get('sublocality') ||
    get('postal_town') ||
    get('administrative_area_level_2');

  // Province: South Africa uses administrative_area_level_1
  const province = get('administrative_area_level_1');

  // Postal code
  const postalCode = get('postal_code');

  return {
    address: address.trim(),
    city,
    province,
    postalCode,
    latitude: place.geometry.location.lat(),
    longitude: place.geometry.location.lng(),
    googlePlaceId: place.place_id ?? '',
    formattedAddress: place.formatted_address ?? '',
  };
}

export function AddressAutocomplete({
  value,
  onChange,
  onPlaceSelect,
  placeholder = 'Start typing an address...',
  disabled = false,
  className,
  error,
}: AddressAutocompleteProps) {
  const inputRef = useRef<HTMLInputElement>(null);
  const autocompleteRef = useRef<google.maps.places.Autocomplete | null>(null);
  const [isSelected, setIsSelected] = useState(false);

  const apiKey = process.env.NEXT_PUBLIC_GOOGLE_MAPS_API_KEY ?? '';

  const { isLoaded, loadError } = useLoadScript({
    googleMapsApiKey: apiKey,
    libraries: LIBRARIES,
  });

  const handlePlaceChanged = useCallback(() => {
    const autocomplete = autocompleteRef.current;
    if (!autocomplete) return;

    const place = autocomplete.getPlace();
    if (!place.geometry) return; // User pressed enter without selecting

    const parsed = parseAddressComponents(place);
    if (parsed) {
      setIsSelected(true);
      onChange(parsed.address);
      onPlaceSelect(parsed);
    }
  }, [onChange, onPlaceSelect]);

  useEffect(() => {
    if (!isLoaded || !inputRef.current || autocompleteRef.current) return;

    const autocomplete = new google.maps.places.Autocomplete(inputRef.current, {
      componentRestrictions: { country: 'za' },
      fields: [
        'address_components',
        'formatted_address',
        'geometry',
        'place_id',
      ],
      types: ['address'],
    });

    autocomplete.addListener('place_changed', handlePlaceChanged);
    autocompleteRef.current = autocomplete;

    return () => {
      google.maps.event.clearInstanceListeners(autocomplete);
      autocompleteRef.current = null;
    };
  }, [isLoaded, handlePlaceChanged]);

  // Reset "selected" state when user types manually
  const handleInputChange = (e: React.ChangeEvent<HTMLInputElement>) => {
    setIsSelected(false);
    onChange(e.target.value);
  };

  if (loadError) {
    return (
      <div className="space-y-2">
        <div className="flex items-center gap-2 rounded-md border border-amber-300 bg-amber-50 px-3 py-2 text-sm text-amber-800">
          <AlertCircle className="h-4 w-4 shrink-0" />
          <span>Address lookup unavailable. Please type your address manually.</span>
        </div>
        <Input
          value={value}
          onChange={(e) => onChange(e.target.value)}
          placeholder="e.g., 123 Main Street, Unit 4B"
          disabled={disabled}
          className={className}
        />
      </div>
    );
  }

  if (!isLoaded) {
    return (
      <div className="relative">
        <Input
          value=""
          placeholder="Loading address lookup..."
          disabled
          className={cn('pl-9', className)}
        />
        <Loader2 className="absolute left-3 top-1/2 h-4 w-4 -translate-y-1/2 animate-spin text-gray-400" />
      </div>
    );
  }

  return (
    <div className="relative">
      <Input
        ref={inputRef}
        value={value}
        onChange={handleInputChange}
        placeholder={placeholder}
        disabled={disabled}
        className={cn(
          'pl-9',
          isSelected && 'border-green-500 focus-visible:border-green-500 focus-visible:ring-green-500/50',
          error && 'border-red-500',
          className
        )}
        autoComplete="off"
      />
      <MapPin
        className={cn(
          'absolute left-3 top-1/2 h-4 w-4 -translate-y-1/2',
          isSelected ? 'text-green-600' : 'text-gray-400'
        )}
      />
      {isSelected && (
        <span className="absolute right-3 top-1/2 -translate-y-1/2 text-xs font-medium text-green-600">
          Verified
        </span>
      )}
    </div>
  );
}
