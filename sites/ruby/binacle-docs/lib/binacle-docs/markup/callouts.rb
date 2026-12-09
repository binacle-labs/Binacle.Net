# frozen_string_literal: true

module Binacle
  module Docs
    module Markup
      # Quotes marked as a warning, a note or another kind, as callouts.
      module Callouts
        ALERT = /\A\s*\[!(\w+)\]\s*/

        private

        def name_callouts(fragment)
          fragment.css('blockquote').each do |quote|
            kind = quote['class'].to_s[/block-(\w+)/, 1] || github_alert(quote)
            next unless kind

            quote.name = 'div'
            quote['class'] = "callout callout--#{kind.downcase}"
            quote.prepend_child(%(<p class="label">#{kind.capitalize}</p>))
          end
        end

        # Takes the [!NOTE] off the first line and gives back its kind.
        def github_alert(quote)
          first = quote.at_css('p')
          marker = first&.inner_html&.match(ALERT)
          return unless marker

          first.inner_html = marker.post_match
          marker[1]
        end
      end
    end
  end
end
