# frozen_string_literal: true

require 'cgi/escape'

module Binacle
  module SitesCore
    # What goes around a section's body: the section element, the container and the label.
    module Frame
      # With no label column, any other band would put its body in the label's place.
      ONE_COLUMN = %w[band--mirrored band--split band--wide].freeze

      private

      def section_html(body, bands, label, id)
        in_grid = label || bands.intersect?(ONE_COLUMN)
        <<~HTML
          #{open_section(bands, id)}
          <div class="container#{' band__grid' if in_grid}">
          #{label_column(label) if label}
          #{body}
          </div>
          </section>
        HTML
      end

      def label_column(label)
        %(<div class="band__label">#{%(<p class="label">#{escape(label.value)}</p>) unless label.value.empty?}</div>)
      end

      def open_section(classes, id)
        %(<section class="#{['band', *classes].join(' ')}"#{%( id="#{escape(id.value)}") if id}>)
      end

      # A mirrored section has no label column, so its label sits over the heading.
      def label_over(heading, label)
        heading.add_previous_sibling(%(<p class="label">#{escape(label.value)}</p>))
        heading.previous_element
      end

      def escape(text)
        CGI.escapeHTML(text)
      end
    end
  end
end
