interface SiteHeaderProps {
  logoUrl?: string
  message?: string
}

export function SiteHeader({ logoUrl, message }: SiteHeaderProps) {
  return (
    <header className="bg-brs-header min-h-[72px]">
      <div className="mx-auto flex items-center px-4 h-[72px]">
        {logoUrl && <img src={logoUrl} alt="Logo" className="object-contain" />}
        {message && <span className="text-white text-lg ml-2.5">{message}</span>}
      </div>
    </header>
  )
}
