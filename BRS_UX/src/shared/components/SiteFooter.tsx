import { getCurrentYear } from '@/shared/utils/date'

interface SiteFooterProps {
  copyrightMessage?: string
}

export function SiteFooter({ copyrightMessage }: SiteFooterProps) {
  const year = getCurrentYear()
  return (
    <footer>
      <div className="mx-auto px-4 py-2">
        <p className="text-sm">
          © {year} {copyrightMessage}
        </p>
      </div>
    </footer>
  )
}
