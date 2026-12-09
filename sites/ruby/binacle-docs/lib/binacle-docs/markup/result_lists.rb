# frozen_string_literal: true

require 'nokogiri'

module Binacle
  module Docs
    module Markup
      # A table marked result-list has five columns: the bin, its size, how full it is, the result and the items.
      module ResultLists
        FILL = /\A\d+(\.\d+)?\z/

        private

        def name_result_lists(fragment)
          fragment.css('table.result-list').each { |table| table.replace(result_list(table)) }
        end

        def result_list(table)
          list = Nokogiri::HTML5.fragment('<ul class="result-list result-list--full"></ul>').first_element_child
          list['aria-label'] = table['aria-label'] if table['aria-label']
          list.inner_html = table.css('tbody tr').map { |row| result_row(result_cells(row)) }.join("\n")
          list
        end

        def result_cells(row)
          cells = row.css('td').map { |cell| cell.inner_html.strip }
          return cells if cells.size == 5 && cells[2].match?(FILL)

          raise ArgumentError, "a result-list row is bin, size, fill, result, items, not: #{cells.join(' | ')}"
        end

        def result_row(cells)
          bin, size, fill, result, items = cells
          <<~HTML.chomp
            <li class="result-list__item"><div class="result-row result-row--static">
              <span class="result-row__title">#{bin} &middot; <span class="mono">#{size}</span></span>
              <span class="result-row__fill"><span class="result-row__fill-track"><span class="result-row__fill-line" style="width:#{fill}%"></span></span><span class="result-row__fill-number">#{fill}%</span></span>
              <span class="result-row__meta"><span>#{result}</span><span>#{items}</span></span>
            </div></li>
          HTML
        end
      end
    end
  end
end
