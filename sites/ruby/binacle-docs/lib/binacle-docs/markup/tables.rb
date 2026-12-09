# frozen_string_literal: true

require 'binacle-sites-core'

module Binacle
  module Docs
    module Markup
      module Tables
        include Binacle::SitesCore::Markup

        private

        # The shared table, in the docs' class and a box that scrolls.
        def name_docs_tables(fragment)
          name_tables(fragment, selector: 'table', cell: ->(cell) { add_class(cell, 'mono') if all_mono?(cell) })
            .each do |table|
              add_class(table, 'table--reference')
              table.wrap('<div class="doc__table-scroll"></div>')
            end
        end

        # Such a cell takes the code's size too, or its row stands taller than the code in it.
        def all_mono?(cell)
          code = cell.css('code.mono')
          code.any? && code.map(&:text).join == cell.text.strip
        end
      end
    end
  end
end
