# frozen_string_literal: true

require 'nokogiri'

module Binacle
  module Docs
    module Markup
      # A table marked bit-diagram has four columns: the size, the name in code, the note and the width. A name
      # marked reserved or more is drawn faint.
      module BitDiagrams
        WIDTH = /\A[1-9]\d*\z/
        FIELD_KINDS = %w[reserved more].freeze

        private

        def name_bit_diagrams(fragment)
          fragment.css('table.bit-diagram').each do |table|
            unless table['aria-label']
              raise ArgumentError, 'a bit-diagram needs an aria-label: a screen reader hears only that'
            end

            table.replace(bit_diagram(table['aria-label'], table.css('tbody tr').map { |row| row.css('td') }))
          end
        end

        def bit_diagram(label, rows)
          fields = rows.map { |cells| bit_field(cells) }
          box = Nokogiri::HTML5.fragment('<div class="bit-diagram" role="img"></div>').first_element_child
          box['style'] = "--cols:#{rows.sum { |cells| cells[3].text.to_i }}"
          box['aria-label'] = label
          box.inner_html = fields.join("\n")
          box
        end

        def bit_field(cells)
          name = bit_name(cells)
          kind = (name.classes & FIELD_KINDS).map { |mark| " bit-diagram__field--#{mark}" }.join
          size, note, width = [cells[0], cells[2], cells[3]].map { |cell| cell.inner_html.strip }
          [
            %(<div class="bit-diagram__field#{kind}" style="--span:#{width}">),
            '<span class="dimension-line dimension-line--small dimension-line--cell">',
            '<span class="dimension-line__tick"></span>',
            %(<span class="dimension-line__number">#{size}</span><span class="dimension-line__tick"></span></span>),
            %(<code class="bit-diagram__name">#{name.inner_html}</code><span class="muted">#{note}</span></div>)
          ].join
        end

        def bit_name(cells)
          name = cells[1]&.at_css('> code')
          return name if cells.size == 4 && name && cells[3].text.strip.match?(WIDTH)

          raise ArgumentError, "a bit-diagram row is size, `name`, note, width, not: #{cells.map(&:text).join(' | ')}"
        end
      end
    end
  end
end
